using System;
using System.IO;
using NUnit.Framework;
using RiseOn.Friends.Editor;
using UnityEditor.Build;

namespace RiseOn.Friends.Tests {
    internal sealed class FriendsPlistTests {
        private string path;
        [SetUp] public void Setup() { path = Path.Combine(Path.GetTempPath(), "friends-" + Guid.NewGuid() + ".plist"); File.WriteAllText(path, "<?xml version=\"1.0\"?><plist version=\"1.0\"><dict><key>Other</key><string>Keep</string></dict></plist>"); }
        [TearDown] public void Teardown() { File.Delete(path); }
        [TestCase(null)] [TestCase("")] [TestCase("  ")] public void MissingReasonBlocksBuild(string reason) { Assert.Throws<BuildFailedException>(() => FriendsValidation.Write(path, reason, false)); }
        [Test] public void ExactAppliedUnicodeReasonIsExported() { const string reason = "Bạn bè & <team>"; FriendsValidation.Write(path, reason, false); Assert.That(FriendsValidation.Read(path), Is.EqualTo(reason)); Assert.That(File.ReadAllText(path), Does.Contain("Keep")); }
        [Test] public void ConflictingKeyBlocksWithoutWriting() { FriendsValidation.Write(path, "External", false); var bytes = File.ReadAllBytes(path); Assert.Throws<BuildFailedException>(() => FriendsValidation.Write(path, "Applied", false)); Assert.That(File.ReadAllBytes(path), Is.EqualTo(bytes)); }
        [Test] public void ExplicitSourceSelectionReplacesOnlyFriendsKey() { FriendsValidation.Write(path, "External", false); FriendsValidation.Write(path, "Applied", true); Assert.That(FriendsValidation.Read(path), Is.EqualTo("Applied")); Assert.That(File.ReadAllText(path), Does.Contain("Keep")); }
        [Test] public void FailedExportWritePreservesTheOriginalAndRemovesTemporaryFile() {
            FriendsValidation.Write(path, "Before", false); var bytes = File.ReadAllBytes(path); File.SetAttributes(path, FileAttributes.ReadOnly);
            try { var error = Assert.Catch<Exception>(() => FriendsValidation.Write(path, "After", true)); Assert.That(error, Is.InstanceOf<UnauthorizedAccessException>().Or.InstanceOf<IOException>()); Assert.That(File.ReadAllBytes(path), Is.EqualTo(bytes)); Assert.That(Directory.GetFiles(Path.GetDirectoryName(path), Path.GetFileName(path) + ".friends-*"), Is.Empty); }
            finally { File.SetAttributes(path, FileAttributes.Normal); }
        }
        [Test] public void DuplicateKeyIsRejected() { FriendsValidation.Write(path, "A", false); var text = File.ReadAllText(path).Replace("</dict>", "<key>NSGKFriendListUsageDescription</key><string>B</string></dict>"); File.WriteAllText(path, text); Assert.Throws<InvalidOperationException>(() => FriendsValidation.Read(path)); }
    }
}