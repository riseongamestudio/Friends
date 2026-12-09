# Đóng góp

Tác giả và reviewer đọc [luật RiseOn](https://github.com/riseongamestudio/upm/blob/15ee0399411f43fb75429b772ec76787bd4f20fe/CONTRIBUTING.md), kiểm sandbox và ghi thay đổi trong CHANGELOG trước khi phát hành.


Người kiểm chạy contract checks bằng .NET SDK 9.0.321 từ repo Auth: `dotnet run --project Tests~/ActionContracts/ActionContractChecks.csproj -c Release -- <Auth> <Friends> <Leaderboard>`. Roslyn kiểm nguồn tên thao tác trên toàn source C# và tài liệu; mutation checks đưa lỗi vào file mới để kiểm bộ chặn. Người bảo trì sửa tên trong FriendsActions và cập nhật tài liệu cùng lượt.
