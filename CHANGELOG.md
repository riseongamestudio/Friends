# Lịch sử thay đổi

Người tích hợp và người bảo trì đọc thay đổi theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/).

## [Unreleased]

## [1.0.0] - 2026-12-05

### Added

- Game dùng FriendsSdk để đọc danh sách, xin quyền đọc và mở UI kết bạn nền tảng qua session Auth 1.0.0.
- Game theo dõi sticky state/invalidation có version, cursor dùng một lần, Busy/cancel waiter và dữ liệu quá hạn 30 ngày lịch.
- Người cấu hình Preview/Apply lý do iOS; Friends tự xuất NSGKFriendListUsageDescription và chặn build khi thiếu/xung đột.
- Người kiểm dùng simulation UIDocument, DebugElement, Unity tests và analyzer semantic ROFR001.
- Người bảo trì kiểm completion ảnh public qua ma trận 90 tổ hợp invalidation/thời điểm/kết quả, cùng ảnh hợp lệ, target identity, hủy waiter và callback từ worker thread.

### Changed

- Game nhận `IReadOnlyList<FriendPlayer>` trong `FriendPage.Players`; `FriendPlayer.Identity` cung cấp `AuthPlayer` cho target dịch vụ. Bản phát hành đầu tiên công khai API FriendPlayer.

### Fixed

- Game không nhận ảnh Success sau khi lease Friends kết thúc trong lần await Auth cuối; Friends kiểm hiệu lực tại completion của `FriendPlayer.LoadPhotoAsync` trên Auth 1.0.0, giữ nguyên lỗi native.

- Người bảo trì kiểm DLL analyzer bằng build xác định, không phụ thuộc đường dẫn clone hoặc Git revision.
- Người tích hợp chọn adapter Android theo runtime platform; mã managed Android cũng được kiểm compile ở iOS.
- Người bảo trì dùng static local helper với context rõ ràng cho Debug và ảnh iOS; field fixture mô phỏng giữ tên với SerializeField và quyền internal.

### Migration

- Người nâng cấp đổi khai báo phần tử `AuthPlayer` lấy từ trang sang `FriendPlayer`, giữ `player.LoadPhotoAsync(token)` và truyền `player.Identity` khi API khác cần `AuthPlayer`. `Identity.LoadPhotoAsync` trả `InvalidPlayer` có hướng dẫn; không có alias/shim/implicit conversion. Bản phát hành đầu tiên dùng API FriendPlayer; không có bản AuthPlayer cũ trên registry.

- Người tích hợp mới thêm AuthSdk.Boot rồi FriendsSdk.Boot, đăng ký invalidation và xóa mọi bản sao/ảnh/derived data khi version invalidation đổi. Người tích hợp cài Apple SDK xác thực trên macOS theo Auth và chuẩn bị lý do iOS trước build.