using System.Collections;
using NUnit.Framework;
using RiseOn.Auth;
using UnityEngine;
using UnityEngine.TestTools;

namespace RiseOn.Friends.PlayTests {
    internal sealed class FriendsLifecycleTests {
        [UnityTest] public IEnumerator BootAndEditorPaginationUseAuthGeneration() {
            var auth = AuthSdk.ConnectAsync(); while (!auth.IsCompleted) yield return null;
            Assert.That(auth.Result.Succeeded, Is.True); Assert.That(AuthSdk.State.Status, Is.EqualTo(AuthStatus.SignedIn));
            FriendsSdk.Initialize(); Assert.That(FriendsSdk.State.Generation, Is.EqualTo(AuthSdk.State.Generation));
            Assert.That(FriendsSdk.State.Access, Is.EqualTo(FriendsAccess.Unknown));
            var first = FriendsSdk.LoadFriendsAsync(2); while (!first.IsCompleted) yield return null;
            Assert.That(first.Result.Succeeded, Is.True); Assert.That(first.Result.Value.Next, Is.Not.Null);
            var next = FriendsSdk.LoadFriendsAsync(2, first.Result.Value.Next); while (!next.IsCompleted) yield return null;
            Assert.That(next.Result.Succeeded, Is.True); Assert.That(next.Result.Value.Players[0].Id, Is.Not.EqualTo(first.Result.Value.Players[0].Id));
            Assert.That(GameObject.Find("Friends simulation (Editor only)")?.GetComponent<UnityEngine.UIElements.UIDocument>(), Is.Not.Null);
            FriendsSdk.Shutdown(); yield return null;
            Assert.That(GameObject.Find("RiseOn Friends"), Is.Null); Assert.That(GameObject.Find("Friends simulation (Editor only)"), Is.Null);
        }
    }
}