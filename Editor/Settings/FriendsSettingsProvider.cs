using System;
using System.IO;
using RiseOn.Auth;
using RiseOn.Utils.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Friends.Editor {
    internal sealed class FriendsSettingsProvider : SettingsProvider {
        private Vector2 scroll;
        private string draft, preview, message;
        internal FriendsSettingsProvider() : base("Project/RiseOn/Friends", SettingsScope.Project) { label = "Friends"; }
        [SettingsProvider] private static SettingsProvider Create() { return new FriendsSettingsProvider(); }
        [MenuItem("RiseOn/Friends/Settings")] internal static void Open() { SettingsService.OpenProjectSettings("Project/RiseOn/Friends"); }
        public override void OnActivate(string searchContext, UnityEngine.UIElements.VisualElement rootElement) { draft = FriendsSettings.Load()?.appliedReason ?? ""; Undo.undoRedoPerformed += Changed; }
        public override void OnDeactivate() { Undo.undoRedoPerformed -= Changed; }
        private void Changed() { preview = null; }
        public override void OnGUI(string searchContext) {
            draft ??= FriendsSettings.Load()?.appliedReason ?? "";
            var width = EditorGUIUtility.labelWidth; EditorGUIUtility.labelWidth = Mathf.Clamp(EditorGUIUtility.currentViewWidth * .38f, 96, 130);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            try {
                SettingsIssue.Draw(FriendsValidation.Issues());
                if (message != null) EditorGUILayout.HelpBox(message, MessageType.Error);
                using (var section = Section.Foldout("Friends.Reason", "Access reason", "Only games installing Friends declare this iOS permission.")) {
                    if (section.Open) {
                        EditorGUILayout.HelpBox("Write the reason players see in the iOS friends permission prompt. Localize InfoPlist.strings in your game. Android uses the platform consent screen.", MessageType.Info);
                        EditorGUI.BeginChangeCheck(); draft = EditorGUILayout.TextArea(draft, GUILayout.MinHeight(54)); if (EditorGUI.EndChangeCheck()) preview = null;
                        EditorGUILayout.LabelField("Applied reason", EditorStyles.boldLabel);
                        EditorGUILayout.LabelField(FriendsSettings.Load()?.appliedReason ?? "No reason applied", EditorStyles.wordWrappedLabel);
                        if (GUILayout.Button("Preview reason changes")) { preview = draft; message = null; }
                        if (preview != null) {
                            EditorGUILayout.HelpBox("Apply writes Assets/Resources/RiseOnFriendsSettings.asset. iOS builds add NSGKFriendListUsageDescription to the exported Info.plist with exactly this value:\n" + preview, MessageType.Info);
                            if (GUILayout.Button("Apply reason")) Run(() => Apply(preview));
                        }
                        var path = FriendsValidation.Export;
                        if (File.Exists(path)) {
                            EditorGUILayout.HelpBox("Last export: " + path + "\nChoose its value as your draft, or explicitly replace its friends reason with the applied value. Other keys stay untouched.", MessageType.Info);
                            if (GUILayout.Button("Use export as draft")) Run(() => { draft = FriendsValidation.Read(path) ?? ""; preview = null; });
                            if (GUILayout.Button("Apply reason to export")) Run(() => FriendsValidation.Write(path, FriendsSettings.Load()?.appliedReason, true));
                        }
                    }
                }
                using (var section = Section.Foldout("Friends.Boot", "Boot", "Add FriendsSdk.Boot after AuthSdk.Boot.")) {
                    if (section.Open) { EditorGUILayout.HelpBox("Friends boot prepares the adapter and observes Auth. It never loads friends or opens consent. LocalOnly keeps local play available.", MessageType.Info); if (GUILayout.Button("Open boot plan")) SettingsService.OpenProjectSettings("Project/RiseOn/Bootstrapper"); }
                }
                using (var section = Section.Foldout("Friends.Simulation", "Editor simulation", "Fixtures use the current AuthSdk simulation session.")) {
                    if (section.Open) {
                        var fixture = FriendsSimulationSettings.instance;
                        ChoiceFieldUtils.Value(new GUIContent("Platform"), new[] { ("Android", AuthPlatform.Android), ("iOS", AuthPlatform.IOS) }, fixture.platform, value => Change(fixture, () => fixture.platform = value));
                        ChoiceFieldUtils.Enum(new GUIContent("Scenario"), fixture.scenario, value => Change(fixture, () => fixture.scenario = value));
                        EditorGUI.BeginChangeCheck(); var count = EditorGUILayout.IntField(new GUIContent("Page count", "Overlay actions only; the SDK has no default page size."), fixture.count); var order = EditorGUILayout.IntField(new GUIContent("Overlay order", "Native simulation range: 30000–32767."), fixture.sortingOrder);
                        if (EditorGUI.EndChangeCheck()) Change(fixture, () => { fixture.count = Math.Max(1, count); fixture.sortingOrder = Mathf.Clamp(order, 30000, 32767); });
                        EditorGUILayout.HelpBox("Library/RiseOn/FriendsSimulation stores fixtures. Match Auth's simulation platform. Changes affect the next operation. Pending holds a callback until Complete pending is pressed.", MessageType.Info);
                        if (EditorApplication.isPlaying && GUILayout.Button("Show simulation controls")) FriendsSimulationOverlay.Show();
                    }
                }
            } finally { EditorGUILayout.EndScrollView(); EditorGUIUtility.labelWidth = width; }
            static void Change(FriendsSimulationSettings settings, Action action) { Undo.RecordObject(settings, "Change Friends simulation"); action(); settings.Store(); }
        }
        private void Run(Action action) { try { action(); message = null; } catch (Exception error) { message = error.Message; } }
        internal static void Apply(string value) {
            FriendsValidation.ValidateReason(value); var settings = FriendsSettings.Load();
            if (settings == null) {
                if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
                const string path = "Assets/Resources/RiseOnFriendsSettings.asset";
                if (File.Exists(path)) throw new IOException("A different asset already occupies " + path + ". Move it before applying Friends settings.");
                settings = ScriptableObject.CreateInstance<FriendsSettings>(); settings.appliedReason = value;
                try {
                    AssetDatabase.CreateAsset(settings, path);
                    if (!AssetDatabase.Contains(settings)) throw new IOException("Unity could not create Friends settings. Your draft is preserved.");
                    Undo.RegisterCreatedObjectUndo(settings, "Apply Friends reason");
                } catch { if (!AssetDatabase.Contains(settings)) UnityEngine.Object.DestroyImmediate(settings); throw; }
            } else {
                using (File.Open(AssetDatabase.GetAssetPath(settings), FileMode.Open, FileAccess.Write, FileShare.ReadWrite)) { }
                Undo.RecordObject(settings, "Apply Friends reason"); settings.appliedReason = value;
            }
            DeferredSave.Request(settings);
        }
    }
}