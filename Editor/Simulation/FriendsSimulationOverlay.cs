using System;
using System.Collections.Generic;
using UnityEditor;
using LitMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiseOn.Friends.Editor {
    internal sealed class FriendsSimulationOverlay : IDisposable {
        private static readonly List<FriendsSimulationOverlay> instances = new();
        private static FriendsSimulationOverlay active;
        private IDisposable subscription;
        private FriendCursor next;
        private long invalidation = -1;
        private GameObject host;
        private UIDocument document;
        private PanelSettings panel;
        private Label state;
                private bool disposed;
        private float opacity;
        private MotionHandle fade;
        internal static void Show() {
            if (!Application.isPlaying || active != null) return;
            active = new FriendsSimulationOverlay(); instances.Add(active); Build(active);

            static void Build(FriendsSimulationOverlay context) {
                // Editor assemblies cannot supply attached MonoBehaviours; only Unity's runtime UIDocument is attached.
                context.host = new GameObject("Friends simulation (Editor only)"); UnityEngine.Object.DontDestroyOnLoad(context.host);
                context.panel = ScriptableObject.CreateInstance<PanelSettings>();
                context.panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Packages/com.riseon.friends/Editor/Simulation/FriendsSimulation.tss");
                context.panel.sortingOrder = FriendsSimulationSettings.instance.sortingOrder;
                context.document = context.host.AddComponent<UIDocument>(); context.document.panelSettings = context.panel;
                var root = context.document.rootVisualElement;
                root.style.position = Position.Absolute; root.style.left = 12; root.style.top = 12; root.style.width = 280;
                root.style.paddingLeft = root.style.paddingRight = root.style.paddingTop = root.style.paddingBottom = 10;
                root.style.backgroundColor = EditorGUIUtility.isProSkin ? new Color(.16f,.16f,.16f,.97f) : new Color(.9f,.9f,.9f,.97f);
                root.style.color = EditorGUIUtility.isProSkin ? Color.white : Color.black;
                root.style.opacity = 0;
                root.Add(new Label("FRIENDS SIMULATION · Editor only"));
                context.state = new Label(); context.state.style.whiteSpace = WhiteSpace.Normal; root.Add(context.state);
                Add(root, "Load friends", async () => { var result = await FriendsSdk.LoadFriendsAsync(FriendsSimulationSettings.instance.count); context.next = result.Succeeded ? result.Value.Next : null; });
                Add(root, "Next page", async () => { if (context.next != null) { var result = await FriendsSdk.LoadFriendsAsync(FriendsSimulationSettings.instance.count, context.next); context.next = result.Succeeded ? result.Value.Next : null; } });
                Add(root, "Refresh friends", async () => { var result = await FriendsSdk.LoadFriendsAsync(FriendsSimulationSettings.instance.count, forceReload: true); context.next = result.Succeeded ? result.Value.Next : null; });
                Add(root, "Request friends access", async () => { await FriendsSdk.RequestFriendsAccessAsync(); });
                Add(root, "Show add friend (search / Messages)", async () => { await FriendsSdk.ShowAddFriendAsync(); });
                Add(root, "Complete pending callback", () => FriendsSimulation.Current?.Complete());
                Add(root, "Recheck permission on resume", FriendsSdk.Resume);
                Add(root, "Hide simulation controls", Close);
                context.subscription = FriendsSdk.ObserveState(value => { if (context.invalidation != value.InvalidationVersion) { context.invalidation = value.InvalidationVersion; context.next = null; } context.state.text = $"{RiseOn.Auth.AuthSdk.State.Platform} · {value.Access}\nGeneration {value.Generation} · Version {value.Version} · Invalidated {value.InvalidationVersion}\n{value.Error}"; });
                context.fade = LMotion.Create(0f, 1f, .2f).Bind(value => { if (!context.disposed) { context.opacity = value; context.document.rootVisualElement.style.opacity = value; } });
                EditorApplication.update += context.Update;
                static void Add(VisualElement root, string text, Action action) { root.Add(new Button(() => { try { action(); } catch (Exception error) { UnityEngine.Debug.LogException(error); } }) { text = text }); }
            }
        }
        internal static void Close() {
            if (active == null) return;
            active.subscription?.Dispose(); active.subscription = null;
            active.document?.rootVisualElement.SetEnabled(false);
            var closing = active; active = null;
            if (closing.fade.IsActive()) closing.fade.Cancel();
            closing.fade = LMotion.Create(closing.opacity, 0f, .2f).WithOnComplete(closing.Dispose).Bind(value => { if (!closing.disposed) closing.document.rootVisualElement.style.opacity = value; });
        }
        internal static void Stop() { foreach (var overlay in instances.ToArray()) overlay.Dispose(); }
        private void Update() {
            if (host == null || !Application.isPlaying) { Dispose(); return; }
        }
        public void Dispose() {
            if (disposed) return;
            disposed = true; if (fade.IsActive()) fade.Cancel(); EditorApplication.update -= Update; subscription?.Dispose(); instances.Remove(this);
            if (active == this) active = null;
            if (host != null) Destroy(host);
            if (panel != null) Destroy(panel);
            static void Destroy(UnityEngine.Object value) { if (Application.isPlaying) UnityEngine.Object.Destroy(value); else UnityEngine.Object.DestroyImmediate(value); }
        }
    }
}