# EduHub – Bài tập CH01: Phân tích yêu cầu & Domain Modeling

- **Môn học:** IN4211 – Phát triển phần mềm hướng đối tượng
- **Sinh viên:** Trần Vũ Tuấn Kiệt
- **MSSV:** 0024419072
- **Giảng viên hướng dẫn:** ThS. Nguyễn Tuấn Kiệt
- **Framework:** .NET 10 Console Application (`net10.0`, `<Nullable>enable</Nullable>`)

## 1. Thiết kế Domain

Hệ thống mô phỏng nghiệp vụ quản lý Câu lạc bộ và Sự kiện sinh viên của Trường Đại học Đồng Tháp gồm 5 thực thể chính đặt trong thư mục `Domain/`:

- **`Club`**: Lưu thông tin CLB (`Id`, `Name`, `Description`, `CreatedAt`, `Members`), hỗ trợ `AddMember(Member)` (chặn trùng MSSV/ID) và `MemberCount()`.
- **`Member`**: Thông tin sinh viên (`Id`, `Name`, `Email`, `StudentCode`, `JoinedAt`) và hành vi `IsActive()`.
- **`Event`**: Sự kiện thuộc 1 CLB (`ClubId` là FK tới `Club.Id`), lưu `Title`, `Date`, `Capacity`, `IsOnline` và kiểm tra chỗ trống qua `HasCapacity(int)`.
- **`Registration`**: Bảng nối nhiều–nhiều giữa `Member` và `Event`, quản lý vòng đời trạng thái (`Pending` → `Confirmed` / `Cancelled`) qua hằng số `RegistrationStatus` cùng các hàm `Confirm()` và `Cancel()`.
- **`CheckIn`**: Bản ghi điểm danh gắn với 1 phiếu `Registration` (`0..1`), dùng hằng số `CheckInMethod` (`QR`, `Manual`, `Online`) và trả về mô tả qua `Summary()`.

Tất cả class đều dùng `private set`, constructor `private`, factory method `static Create(...)` kèm kiểm tra dữ liệu đầu vào và XML doc comment `/// <summary>`.

Xem thêm chi tiết tại:
- [User Stories](docs/user-stories.md)
- [Class Diagram](docs/class-diagram.md)

## 2. Cách chạy ứng dụng

Mở PowerShell tại thư mục chứa `ch01.EDUHUB.csproj` và chạy:

```powershell
dotnet build
dotnet run