using System;
using System.Threading.Tasks;
using RiseOn.Auth;

namespace RiseOn.Friends {
    internal interface IFriendsPlatform : IDisposable {
        AuthPlatform Platform { get; }
        Task<Result<FriendsAccess>> CheckAccess(bool resume = false);
        Task<Result<FriendsAccess>> RequestAccess();
        Task<Result<NativePage>> Load(int count, bool first, bool force);
        Task<Result<FriendPresentation>> Show(AuthPlayer target);
        void Invalidate();
    }
    internal sealed class NativePage {
        internal FriendRecord[] players = Array.Empty<FriendRecord>();
        internal bool more;
        internal bool fresh;
    }
    internal sealed class FriendRecord {
        internal string id;
        internal string name;
        internal Func<Task<RiseOn.Auth.Result<AuthPhoto>>> photo;
    }
    internal sealed class UnsupportedPlatform : IFriendsPlatform {
        public AuthPlatform Platform => AuthPlatform.Unsupported;
        public Task<Result<FriendsAccess>> CheckAccess(bool resume = false) { return Task.FromResult(new Result<FriendsAccess>(FriendsAccess.Unsupported)); }
        public Task<Result<FriendsAccess>> RequestAccess() { return Task.FromResult(new Result<FriendsAccess>(new FriendsError(FriendsCode.Unsupported, "RequestAccess", Platform))); }
        public Task<Result<NativePage>> Load(int count, bool first, bool force) { return Task.FromResult(new Result<NativePage>(new FriendsError(FriendsCode.Unsupported, "Load", Platform))); }
        public Task<Result<FriendPresentation>> Show(AuthPlayer target) { return Task.FromResult(new Result<FriendPresentation>(new FriendsError(FriendsCode.Unsupported, "ShowAddFriend", Platform))); }
        public void Invalidate() { }
        public void Dispose() { }
    }
}