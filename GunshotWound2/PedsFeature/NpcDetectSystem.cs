namespace GunshotWound2.PedsFeature {
    using System;
    using System.Diagnostics;
    using Compat;
    using Configs;
    using GTA;
    using GTA.Math;
    using Scellecs.Morpeh;
    using Services;

    public sealed class NpcDetectSystem : ISystem {
        private const double MAX_TIME_TO_FIND_IN_MS = 1d;

        private readonly SharedData sharedData;
        private readonly Stopwatch stopwatch;

        private Ped[] npcToProcess;
        private int nextPedIndex;

        private float[] distancesToPlayer = [];

        public EcsWorld World { get; set; }

        public NpcDetectSystem(SharedData sharedData) {
            this.sharedData = sharedData;

            stopwatch = Stopwatch.StartNew();
        }

        void IInitializer.OnAwake() { }
        void IDisposable.Dispose() { }

        public void OnUpdate(float deltaTime) {
            if (sharedData.mainConfig.pedsConfig.UseVanillaHealthSystem) {
                return;
            }

            stopwatch.Restart();
            Ped playerPed = Game.Player.Character;
            WorldService worldService = sharedData.worldService;
            bool refreshPeds = worldService.forceRefreshRequest
                               || npcToProcess == null
                               || nextPedIndex >= npcToProcess.Length;

            if (refreshPeds) {
                npcToProcess = GTA.World.GetAllPeds();
                SortByDistance(npcToProcess, playerPed.Position);

                nextPedIndex = 0;
                worldService.forceRefreshRequest = false;
            }

            while (nextPedIndex < npcToProcess.Length) {
                if (stopwatch.Elapsed.TotalMilliseconds > MAX_TIME_TO_FIND_IN_MS) {
                    break;
                }

                Ped pedToCheck = npcToProcess[nextPedIndex++];
                if (pedToCheck == playerPed) {
                    continue;
                }

                if (IsReadyToConvert(pedToCheck) && IsInTargetList(pedToCheck, playerPed)) {
                    worldService.EnqueueToConvert(pedToCheck);
                }
            }

            stopwatch.Stop();
        }

        private void SortByDistance(Ped[] peds, Vector3 playerPosition) {
            if (distancesToPlayer.Length < peds.Length) {
                distancesToPlayer = new float[peds.Length];
            }

            for (var i = 0; i < peds.Length; i++) {
                distancesToPlayer[i] = ShvdnCompat.VectorDistance(peds[i].Position, playerPosition);
            }

            Array.Sort(distancesToPlayer, peds, 0, peds.Length);
        }

        private bool IsReadyToConvert(Ped ped) {
            return !sharedData.worldService.IsConverted(ped)
                   && !ped.IsPlayer
                   && ped.IsHuman
                   && !ped.IsDead
                   && !PedEffects.IsPedInWrithe(ped);
        }

        private bool IsInTargetList(Ped pedToCheck, Ped playerPed) {
            GswTargets targets = sharedData.mainConfig.pedsConfig.Targets;
            if (targets == GswTargets.ALL) {
                return true;
            }

            Relationship relationship = playerPed.GetRelationshipWithPed(pedToCheck);
            switch (relationship) {
                case Relationship.Companion:   return HasFlag(targets, GswTargets.COMPANION);
                case Relationship.Respect:     return HasFlag(targets, GswTargets.RESPECT);
                case Relationship.Like:        return HasFlag(targets, GswTargets.LIKE);
                case Relationship.Neutral:     return HasFlag(targets, GswTargets.NEUTRAL);
                case Relationship.Dislike:     return HasFlag(targets, GswTargets.DISLIKE);
                case Relationship.Hate:        return HasFlag(targets, GswTargets.HATE);
                case Relationship.Pedestrians: return HasFlag(targets, GswTargets.PEDESTRIAN);
                case Relationship.Dead:        return false;
                default:                       return false;
            }
        }

        private static bool HasFlag(GswTargets value, GswTargets flag) {
            var targetInt = (int)value;
            var flagInt = (int)flag;
            return (targetInt & flagInt) == flagInt;
        }
    }
}