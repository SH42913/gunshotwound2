namespace GunshotWound2.Compat {
    using System;
    using System.Collections.Generic;
    using LemonUI;
    using LemonUI.Menus;
    using Menu.Model;
    using Utils;

    public sealed class LemonUiMenuBackend : IMenuBackend {
        private const int MAX_DEPTH = 8;

        private readonly string bannerTitle;
        private readonly ILogger logger;

        private readonly ObjectPool pool = [];
        private readonly List<PageNode> allNodes = [];

        private PageNode rootNode;
        private bool disposed;

        public bool IsVisible => !disposed && pool.AreAnyVisible;

        public LemonUiMenuBackend(string bannerTitle, ILogger logger) {
            this.bannerTitle = bannerTitle;
            this.logger = logger;
        }

        public void Open(IMenuPage root) {
            if (disposed) {
                return;
            }

            SafeDestroyAll();
            try {
                rootNode = CreateNode(root, depth: 0);
                rootNode.menu.Visible = true;
            } catch (Exception exception) {
                LogException(nameof(Open), exception);
                SafeDestroyAll();
            }
        }

        public void Close() {
            try {
                pool.HideAll();
            } catch (Exception exception) {
                LogException(nameof(Close), exception);
            }
        }

        public void Refresh() {
            try {
                PageNode visibleNode = null;
                foreach (PageNode node in allNodes) {
                    if (node.menu.Visible) {
                        visibleNode = node;
                        break;
                    }
                }

                if (visibleNode != null) {
                    BuildNode(visibleNode);
                }
            } catch (Exception exception) {
                LogException(nameof(Refresh), exception);
            }
        }

        public void Process() {
            if (disposed) {
                return;
            }

            try {
                pool.Process();
            } catch (Exception exception) {
                LogException(nameof(Process), exception);
                SafeDestroyAll();
            }
        }

        public void Dispose() {
            if (disposed) {
                return;
            }

            SafeDestroyAll();
            disposed = true;
        }

        private PageNode CreateNode(IMenuPage page, int depth) {
            var menu = new NativeMenu(bannerTitle, page.Title ?? string.Empty);
            var node = new PageNode(page, menu, depth);
            menu.Opening += (_, _) => BuildNode(node);

            pool.Add(menu);
            allNodes.Add(node);
            return node;
        }

        private void BuildNode(PageNode node) {
            NativeMenu menu = node.menu;
            int selectedIndex = menu.SelectedIndex;

            RemoveChildren(node);
            menu.Clear();

            try {
                node.page.Build(new Builder(this, node));
            } catch (Exception exception) {
                LogException($"{nameof(BuildNode)}({node.page.GetType().Name})", exception);
            }

            // Clear() resets selection to the first item, keep the cursor where it was (e.g. after returning from a submenu)
            int count = menu.Items.Count;
            if (selectedIndex >= 0 && count > 0) {
                menu.SelectedIndex = Math.Min(selectedIndex, count - 1);
            }
        }

        private void RemoveChildren(PageNode node) {
            foreach (PageNode child in node.children) {
                RemoveNode(child);
            }

            node.children.Clear();
        }

        private void RemoveNode(PageNode node) {
            RemoveChildren(node);
            if (node.menu.Visible) {
                node.menu.Visible = false;
            }

            pool.Remove(node.menu);
            allNodes.Remove(node);
        }

        private void DestroyAll() {
            if (rootNode != null) {
                RemoveNode(rootNode);
                rootNode = null;
            }
        }

        private void SafeDestroyAll() {
            try {
                pool.HideAll();
                DestroyAll();
            } catch (Exception exception) {
                LogException(nameof(SafeDestroyAll), exception);
            }
        }

        private void Invoke(Action action, string label) {
            try {
                action?.Invoke();
            } catch (Exception exception) {
                LogException($"menu item '{label}'", exception);
            }
        }

        private void LogException(string where, Exception exception) {
            logger.WriteError($"{nameof(LemonUiMenuBackend)} failed in {where}: {exception}");
        }

        private sealed class PageNode {
            public readonly IMenuPage page;
            public readonly NativeMenu menu;
            public readonly int depth;
            public readonly List<PageNode> children = [];

            public PageNode(IMenuPage page, NativeMenu menu, int depth) {
                this.page = page;
                this.menu = menu;
                this.depth = depth;
            }
        }

        private sealed class Builder : IMenuBuilder {
            private readonly LemonUiMenuBackend backend;
            private readonly PageNode node;

            public Builder(LemonUiMenuBackend backend, PageNode node) {
                this.backend = backend;
                this.node = node;
            }

            public void AddButton(string label, string description, Action onActivate, bool enabled = true, string rightLabel = null) {
                var item = new NativeItem(label ?? string.Empty, description ?? string.Empty, rightLabel ?? string.Empty) {
                    Enabled = enabled,
                };

                item.Activated += (_, _) => backend.Invoke(onActivate, label);
                node.menu.Add(item);
            }

            public void AddSubmenu(IMenuPage page, string description = null, bool enabled = true) {
                if (page == null) {
                    return;
                }

                int depth = node.depth + 1;
                if (depth >= MAX_DEPTH) {
                    backend.logger.WriteError(
                        $"{nameof(LemonUiMenuBackend)}: page {page.GetType().Name} exceeds max menu depth {MAX_DEPTH}");

                    return;
                }

                // Submenu content is built lazily in its own Opening event
                PageNode child = backend.CreateNode(page, depth);
                node.children.Add(child);

                // NativeSubmenuItem copies menu.Description into itself every frame, so the description goes to the menu.
                // Its title is taken from menu.Name only once, so set it explicitly
                child.menu.Description = description ?? string.Empty;
                NativeSubmenuItem item = node.menu.AddSubMenu(child.menu);
                item.Title = page.Title ?? string.Empty;
                item.Enabled = enabled;
            }

            public void AddCheckbox(string label, string description, bool value, Action<bool> onChanged, bool enabled = true) {
                var item = new NativeCheckboxItem(label ?? string.Empty, description ?? string.Empty, value) {
                    Enabled = enabled,
                };

                item.CheckboxChanged += (_, _) => backend.Invoke(() => onChanged?.Invoke(item.Checked), label);
                node.menu.Add(item);
            }

            public void AddSeparator(string label = null) {
                node.menu.Add(new NativeSeparatorItem(label ?? string.Empty));
            }

            public void AddLabel(string label, string description = null, string rightLabel = null) {
                node.menu.Add(new NativeItem(label ?? string.Empty, description ?? string.Empty, rightLabel ?? string.Empty));
            }
        }
    }
}