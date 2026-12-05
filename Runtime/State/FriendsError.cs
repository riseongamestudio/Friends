using RiseOn.Auth;

namespace RiseOn.Friends {
    public sealed class FriendsError {
        public FriendsCode Code { get; }
        public string Operation { get; }
        public AuthPlatform Platform { get; }
        public string Message { get; }
        public string Domain { get; }
        public string NativeCode { get; }
        internal FriendsError(FriendsCode code, string operation, AuthPlatform platform, string message = null, string domain = null, string nativeCode = null) {
            Code = code; Operation = operation; Platform = platform; Message = message; Domain = domain; NativeCode = nativeCode;
        }
        public override string ToString() { return $"{Operation}: {Code} ({Platform}; {Domain}/{NativeCode})"; }
    }
    public sealed class Result<T> {
        public bool Succeeded => Error == null;
        public T Value { get; }
        public FriendsError Error { get; }
        internal Result(T value) { Value = value; }
        internal Result(FriendsError error) { Error = error ?? throw new System.ArgumentNullException(nameof(error)); }
    }
}