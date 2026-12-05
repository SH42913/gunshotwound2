namespace GunshotWound2.InventoryFeature {
    using Configs;
    using GTA;
    using GTA.Math;
    using PedsFeature;
    using PlayerFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class InventoryUseSystem : ISystem {
        private const float MAX_USE_RANGE = 3f;

        private readonly SharedData sharedData;
        private Filter usages;
        private Request<UseItemRequest> useItemRequest;
        private AspectFactory<PedWithInventory> pedWithInventoryAspect;

        private int errorPost;
        private int successPost;

        public EcsWorld World { get; set; }

        public InventoryUseSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void OnAwake() {
            usages = World.Filter.Extend<PedWithInventory>().With<CurrentlyUsingItem>();
            useItemRequest = World.GetRequest<UseItemRequest>();
            pedWithInventoryAspect = World.GetAspectFactory<PedWithInventory>();
        }

        public void OnUpdate(float deltaTime) {
            ProcessUsages(deltaTime);
            World.Commit();
            ProcessRequests();
        }

        public void Dispose() {
            StopProgressIndicator();
        }

        private void ProcessUsages(float deltaTime) {
            if (usages.IsEmpty()) {
                StopProgressIndicator();
                return;
            }

            foreach (EcsEntity owner in usages) {
                PedWithInventory aspect = pedWithInventoryAspect.Get(owner);
                ref Inventory inventory = ref aspect.Inventory;
                ref ConvertedPed convertedPed = ref aspect.Ped;
                ref CurrentlyUsingItem currentUsing = ref owner.GetComponent<CurrentlyUsingItem>();
                currentUsing.remainingTime -= deltaTime;

                bool ownerExists = convertedPed.thisPed.Exists();
                bool removeProgress;
                if (!ownerExists || convertedPed.thisPed.IsDead) {
                    removeProgress = true;
                } else if (!IsValidTarget(currentUsing.target)) {
#if DEBUG
                    sharedData.logger.WriteInfo($"Target of {currentUsing.itemTemplate.key} of {inventory.modelHash} is gone");
#endif
                    removeProgress = true;
                } else {
                    var context = new ItemUseContext(sharedData,
                                                     currentUsing.itemTemplate,
                                                     owner,
                                                     currentUsing.target,
                                                     isInProgress: true);

                    if (currentUsing.remainingTime > 0f) {
                        UpdateUsing(context, convertedPed, inventory, out removeProgress);
                    } else {
                        HandleFinish(context, ref inventory, convertedPed);
                        removeProgress = true;
                    }
                }

                if (removeProgress) {
                    if (ownerExists) {
                        convertedPed.thisPed.Task.ClearSecondary();
                    }

                    owner.RemoveComponent<CurrentlyUsingItem>();
                }
            }
        }

        private static bool IsValidTarget(EcsEntity target) {
            if (target.IsNullOrDisposed()) {
                return false;
            }

            ref ConvertedPed convertedTarget = ref target.GetComponent<ConvertedPed>(out bool hasPed);
            return hasPed && convertedTarget.thisPed.Exists();
        }

        private void ProcessRequests() {
            foreach (UseItemRequest request in useItemRequest.Consume()) {
                ProcessRequest(request);
            }
        }

        private void ProcessRequest(in UseItemRequest request) {
            EcsEntity owner = request.owner;
            if (owner.IsNullOrDisposed()) {
                return;
            }

            if (request.item == null) {
                sharedData.logger.WriteError("Trying to use null item");
                return;
            }

            ref ConvertedPed convertedOwner = ref owner.GetComponent<ConvertedPed>(out bool hasPed);
            if (!hasPed) {
                sharedData.logger.WriteError($"Trying to use {request.item.key} by invalid owner");
                return;
            }

            bool isPlayer = convertedOwner.isPlayer;
            if (request.instant) {
                ProcessInstantUse(request, isPlayer);
                return;
            }

            bool success = TryProcessRequest(request, out string message);
            if (!isPlayer) {
                return;
            }

            if (success) {
                ShowSuccess(message, blinking: false);

                string progressString = !string.IsNullOrEmpty(request.item.progressDescriptionKey)
                        ? sharedData.localeConfig.GetTranslation(request.item.progressDescriptionKey)
                        : sharedData.localeConfig.AnyItemProgress;

                sharedData.uiService.ShowProgressIndicator(progressString);
            } else {
                ShowError(message);
            }
        }

        private bool TryProcessRequest(in UseItemRequest request, out string message) {
            EcsEntity owner = request.owner;
            if (owner.Has<CurrentlyUsingItem>()) {
#if DEBUG
                sharedData.logger.WriteInfo("Can't use item due hands are busy");
#endif
                message = sharedData.localeConfig.HandsAreBusy;
                return false;
            }

            if (!TryCreateUseContext(request, out ItemUseContext context, out message)) {
                return false;
            }

            ItemTemplate item = context.item;
            EcsEntity target = context.target;
            if (!CanUse(context, out message)) {
#if DEBUG
                sharedData.logger.WriteInfo($"{owner.GetComponent<Inventory>().modelHash} failed start condition of {item.key}");
#endif
                return false;
            }

            ref ConvertedPed convertedOwner = ref owner.GetComponent<ConvertedPed>();
            ref ConvertedPed convertedTarget = ref target.GetComponent<ConvertedPed>();
            int durationInMs = item.applyDuration.ConvertToMilliSec();
            if (!convertedTarget.isPlayer && !convertedTarget.isRagdoll) {
                convertedTarget.thisPed.Task.StandStill(durationInMs);
            }

            message = item.effect.OnStart(context);
            PlayUseAnimation(context, convertedOwner, convertedTarget, durationInMs);

            owner.SetComponent(new CurrentlyUsingItem {
                itemTemplate = item,
                target = target,
                remainingTime = item.applyDuration,
            });

#if DEBUG
            sharedData.logger.WriteInfo($"Success start {item.key} usage for {owner.GetComponent<Inventory>().modelHash}");
#endif
            return true;
        }

        private void ProcessInstantUse(in UseItemRequest request, bool isPlayer) {
            if (TryCreateUseContext(request, out ItemUseContext context, out string message)) {
                ref Inventory inventory = ref context.owner.GetComponent<Inventory>();
                ref ConvertedPed convertedOwner = ref context.owner.GetComponent<ConvertedPed>();
                HandleFinish(context, ref inventory, convertedOwner);
            } else if (isPlayer) {
                ShowError(message);
            }
        }

        private bool TryCreateUseContext(in UseItemRequest request, out ItemUseContext context, out string failMessage) {
            EcsEntity owner = request.owner;
            ItemTemplate item = request.item;
            ref Inventory inventory = ref owner.GetComponent<Inventory>();
            if (!inventory.Has(item)) {
#if DEBUG
                sharedData.logger.WriteInfo($"{inventory.modelHash} doesn't have enough of {item.key}");
#endif
                failMessage = GetNoItemMessage(item);
                context = default;
                return false;
            }

            EcsEntity target = request.target ?? owner;
            if (!IsValidTarget(target)) {
#if DEBUG
                sharedData.logger.WriteInfo($"Can't use {item.key} of {inventory.modelHash}, target is gone");
#endif
                failMessage = null;
                context = default;
                return false;
            }

            context = new ItemUseContext(sharedData, item, owner, target, isInProgress: false);
            failMessage = null;
            return true;
        }

        private bool CanUse(in ItemUseContext context, out string message) {
            if (!context.item.effect.CanUse(context, out message)) {
                return false;
            }

            ref ConvertedPed convertedOwner = ref context.owner.GetComponent<ConvertedPed>();
            ref ConvertedPed convertedTarget = ref context.target.GetComponent<ConvertedPed>();
            if (!IsAbleToInteract(convertedOwner, convertedTarget)) {
                message = sharedData.localeConfig.StayStillWhileUsingItem;
                return false;
            }

            return true;
        }

        private static bool IsAbleToInteract(in ConvertedPed owner, in ConvertedPed target) {
            Ped ownerPed = owner.thisPed;
            Ped targetPed = target.thisPed;
            if (ownerPed.Handle == targetPed.Handle) {
                return target.IsAbleToDoSomething();
            }

            Vehicle vehicle = ownerPed.CurrentVehicle;
            if (vehicle != null) {
                if (vehicle != targetPed.CurrentVehicle) {
                    return false;
                }

                return owner.IsAbleToDoSomething() && target.IsAbleToDoSomething();
            }

            return (targetPed.IsRagdoll || target.IsAbleToDoSomething())
                   && owner.IsAbleToDoSomething()
                   && ownerPed.IsInRange(targetPed.Position, MAX_USE_RANGE);
        }

        private static void PlayUseAnimation(in ItemUseContext context,
                                             in ConvertedPed convertedOwner,
                                             in ConvertedPed convertedTarget,
                                             int durationInMs) {
            ItemTemplate item = context.item;
            Ped ownerPed = convertedOwner.thisPed;
            var flags = AnimationFlags.Secondary;
            (string dict, string name) animation;
            if (context.IsSelfUse) {
                animation = item.selfAnimation;
                flags |= AnimationFlags.UpperBodyOnly;
            } else {
                if (convertedTarget.isRagdoll) {
                    animation = item.otherRagdollAnimation;
                } else {
                    animation = item.otherAnimation;
                    flags |= AnimationFlags.UpperBodyOnly;
                }

                if (ownerPed.CurrentVehicle == null) {
                    ownerPed.Task.TurnTo(convertedTarget.thisPed, durationInMs);
                    RotatePedToOther(ownerPed, convertedTarget.thisPed);
                }
            }

            ownerPed.Task.PlayAnimation(new CrClipAsset(animation.dict, animation.name),
                                        AnimationBlendDelta.NormalBlendIn,
                                        AnimationBlendDelta.NormalBlendOut,
                                        durationInMs,
                                        flags,
                                        startPhase: 0f);
        }

        private static void RotatePedToOther(Ped ped, Ped other) {
            Vector3 up = ped.UpVector;
            Vector3 direction = other.BelowPosition - ped.BelowPosition;
            ped.Quaternion = Quaternion.LookRotation(direction, up);
        }

        private void UpdateUsing(in ItemUseContext context,
                                 in ConvertedPed convertedOwner,
                                 in Inventory inventory,
                                 out bool removeProgress) {
            if (CanUse(context, out string message)) {
                if (convertedOwner.isPlayer && convertedOwner.thisPed.CurrentVehicle.IsValid()) {
                    PlayerEffects.DisableVehicleControlThisFrame();
                }

                removeProgress = false;
                return;
            }

#if DEBUG
            sharedData.logger.WriteInfo($"Item {context.item.key} of {inventory.modelHash} was canceled during progress");
#endif
            ShowError(message);
            removeProgress = true;
        }

        private void HandleFinish(in ItemUseContext context, ref Inventory inventory, in ConvertedPed convertedOwner) {
            ItemTemplate item = context.item;
            if (!item.effect.CanUse(context, out string message) || !TryConsume(item, ref inventory, convertedOwner, out message)) {
#if DEBUG
                sharedData.logger.WriteInfo($"Item {item.key} of {inventory.modelHash} usage was failed during finish");
#endif
                ShowError(message);
                return;
            }

            item.effect.ApplyEffect(context, out message);
#if DEBUG
            int amount = inventory.AmountOf(item);
            sharedData.logger.WriteInfo($"Item {item.key} of {inventory.modelHash} successfully used, amount={amount}");
#endif
            PlayThanksSpeech(context);
            ShowSuccess(message, blinking: true);
        }

        private bool TryConsume(ItemTemplate item, ref Inventory inventory, in ConvertedPed convertedOwner, out string message) {
            InventoryConfig inventoryConfig = sharedData.mainConfig.inventoryConfig;
            bool dontConsume = inventoryConfig.DontSpendMedicalItemsInEmergencyVehicles && convertedOwner.IsInEmergencyVehicle(out _);
            if (dontConsume || inventory.Consume(item)) {
                message = null;
                return true;
            }

            message = GetNoItemMessage(item);
            return false;
        }

        private string GetNoItemMessage(ItemTemplate item) {
            string itemCountString = item.GetPluralTranslation(sharedData.localeConfig, count: 0);
            return $"{sharedData.localeConfig.YourInventory} {itemCountString}";
        }

        private static void PlayThanksSpeech(in ItemUseContext context) {
            if (context.IsSelfUse) {
                return;
            }

            ref ConvertedPed convertedTarget = ref context.target.GetComponent<ConvertedPed>();
            if (!convertedTarget.isRagdoll) {
                convertedTarget.thisPed.PlayAmbientSpeech("GENERIC_THANKS", SpeechModifier.AllowRepeat);
            }
        }

        private void StopProgressIndicator() {
            if (sharedData.uiService.IsShowingProgress) {
                sharedData.uiService.HideProgressIndicator();
            }
        }

        private void ShowError(string message) {
            if (string.IsNullOrEmpty(message)) {
                return;
            }

            sharedData.notifier.HideOne(successPost);
            errorPost = sharedData.notifier.ReplaceOne(message, blinking: true, errorPost, Notifier.Color.RED);
        }

        private void ShowSuccess(string message, bool blinking) {
            if (string.IsNullOrEmpty(message)) {
                return;
            }

            successPost = sharedData.notifier.ReplaceOne(message, blinking, successPost, Notifier.Color.GREEN);
        }
    }
}