using RiseOn.Bootstrapper;
using UnityEngine;

namespace RiseOn.Friends {
    internal sealed class FriendsSettings : ScriptableObject {
        [SerializeField] internal BootStepSettings boot = FriendsBootStep.Defaults();
        [SerializeField] internal string appliedReason;
        internal static FriendsSettings Load() { return Resources.Load<FriendsSettings>("RiseOnFriendsSettings"); }
    }
}