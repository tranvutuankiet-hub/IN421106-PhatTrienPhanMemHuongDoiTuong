# User Stories – Hệ thống EduHub

## 1. Sinh viên (Student)

### US-01: Đăng ký tham gia Câu lạc bộ
**As a** Sinh viên, **I want** gửi yêu cầu đăng ký tham gia một Câu lạc bộ (CLB), **so that** tôi có thể trở thành thành viên và tham gia các hoạt động ngoại khóa của CLB đó.

**Acceptance Criteria:**
- **Given** sinh viên đã cung cấp đầy đủ họ tên, email hợp lệ (có ký tự `@`) và mã số sinh viên (MSSV), **When** sinh viên gửi yêu cầu tham gia CLB "Tech Club", **Then** hệ thống tạo hồ sơ thành viên (`Member`) hợp lệ để chờ Ban CLB/Admin phê duyệt.
- **Given** sinh viên nhập thiếu họ tên, MSSV hoặc email sai định dạng, **When** gửi yêu cầu đăng ký, **Then** hệ thống từ chối và thông báo lỗi dữ liệu đầu vào cụ thể.
- **Given** sinh viên đã là thành viên của CLB đó (trùng MSSV hoặc `Member.Id`), **When** gửi yêu cầu tham gia lại, **Then** hệ thống báo lỗi trùng lặp và không thêm bản ghi mới.

---

### US-02: Đăng ký tham dự sự kiện
**As a** Sinh viên, **I want** đăng ký tham dự một sự kiện do CLB tổ chức, **so that** tôi được giữ chỗ trước khi sự kiện diễn ra.

**Acceptance Criteria:**
- **Given** sự kiện đang còn chỗ (`registeredCount < Capacity`) và sinh viên chưa đăng ký sự kiện đó, **When** sinh viên bấm đăng ký sự kiện, **Then** hệ thống tạo phiếu `Registration` mới với trạng thái `Pending` và ghi nhận thời gian `RegisteredAt`.
- **Given** sự kiện đã đủ số lượng tối đa (`registeredCount >= Capacity`), **When** sinh viên cố gắng đăng ký, **Then** hệ thống từ chối đăng ký và thông báo sự kiện đã hết chỗ.
- **Given** phiếu đăng ký đang ở trạng thái `Pending`, **When** được xác nhận (`Confirm()`), **Then** trạng thái chuyển sang `Confirmed`; nếu phiếu đã bị hủy (`Cancelled`), hệ thống không cho xác nhận lại và ném `InvalidOperationException`.

---

### US-03: Check-in tại sự kiện
**As a** Sinh viên, **I want** thực hiện check-in khi tham gia sự kiện (bằng QR, thủ công hoặc online), **so that** sự có mặt của tôi được ghi nhận chính thức cho việc điểm danh.

**Acceptance Criteria:**
- **Given** sinh viên có phiếu đăng ký hợp lệ ở trạng thái `Confirmed`, **When** sinh viên check-in bằng một trong các hình thức hợp lệ (`QR`, `Manual`, `Online`), **Then** hệ thống tạo bản ghi `CheckIn` gắn với `RegistrationId`, thời điểm `CheckedInAt` và trả về chuỗi tóm tắt qua `Summary()`.
- **Given** hình thức check-in bị bỏ trống hoặc không nằm trong danh sách cho phép, **When** tạo bản ghi check-in, **Then** hệ thống từ chối và báo lỗi dữ liệu không hợp lệ.
- **Given** phiếu đăng ký đã có một bản ghi check-in trước đó (quan hệ `1 - 0..1`), **When** sinh viên check-in lần nữa, **Then** hệ thống từ chối để tránh điểm danh trùng lặp.

---

## 2. Ban CLB (Club Board)

### US-04: Tạo sự kiện mới
**As a** Ban CLB, **I want** tạo một sự kiện mới thuộc quyền quản lý của CLB (có tiêu đề, ngày tổ chức, sức chứa và hình thức trực tuyến/trực tiếp), **so that** sinh viên có thể xem thông tin và đăng ký tham dự.

**Acceptance Criteria:**
- **Given** Ban CLB nhập `ClubId` hợp lệ, tiêu đề sự kiện không rỗng, ngày tổ chức hợp lệ và `Capacity > 0`, **When** lưu sự kiện, **Then** hệ thống khởi tạo thành công đối tượng `Event` gắn với CLB tương ứng.
- **Given** `Capacity <= 0` hoặc tiêu đề để trống, **When** Ban CLB tạo sự kiện, **Then** hệ thống từ chối tạo và trả về thông báo lỗi xác thực.
- **Given** sự kiện được tạo là hình thức online (`IsOnline = true`), **When** hiển thị thông tin sự kiện, **Then** hệ thống đánh dấu đúng cờ `IsOnline` và hỗ trợ phương thức check-in `Online`.

---

### US-05: Xem danh sách thành viên CLB
**As a** Ban CLB, **I want** xem danh sách và tổng số thành viên hiện có của CLB, **so that** tôi có thể theo dõi quy mô và thông tin liên lạc của từng sinh viên.

**Acceptance Criteria:**
- **Given** CLB đã có thành viên được thêm vào danh sách, **When** Ban CLB mở danh sách thành viên, **Then** hệ thống hiển thị đầy đủ họ tên, MSSV, email, ngày tham gia và trạng thái hoạt động (`IsActive()`).
- **Given** CLB hiện có `N` thành viên hợp lệ, **When** gọi `MemberCount()`, **Then** hệ thống trả về đúng con số `N`.
- **Given** CLB mới tạo chưa có thành viên nào, **When** xem danh sách, **Then** `MemberCount()` trả về `0` và giao diện hiển thị thông báo danh sách trống thay vì gây lỗi null.

---

### US-06: Xuất báo cáo tham dự sự kiện
**As a** Ban CLB, **I want** xuất báo cáo tổng hợp tình hình tham dự sự kiện (số lượng đăng ký, số lượng đã check-in và danh sách tên sinh viên), **so that** tôi có dữ liệu đánh giá hiệu quả tổ chức và nộp minh chứng cho nhà trường.

**Acceptance Criteria:**
- **Given** sự kiện có dữ liệu đăng ký và check-in, **When** Ban CLB yêu cầu xuất báo cáo, **Then** báo cáo hiển thị chính xác tổng số lượt đăng ký, số lượt `Confirmed`, số lượt đã `CheckIn` và danh sách tên tương ứng.
- **Given** một bản ghi check-in tồn tại, **When** đưa vào báo cáo, **Then** hệ thống sử dụng định dạng tóm tắt rõ ràng từ `CheckIn.Summary()` gồm mã phiếu, hình thức và thời gian.
- **Given** sự kiện chưa có ai đăng ký hoặc check-in, **When** xuất báo cáo, **Then** hệ thống vẫn hiển thị đầy đủ các mục báo cáo với số liệu `0` và không phát sinh ngoại lệ.

---

## 3. Admin

### US-07: Quản lý Câu lạc bộ
**As an** Admin, **I want** tạo mới và quản lý thông tin các Câu lạc bộ trong trường, **so that** toàn bộ dữ liệu CLB được chuẩn hóa và quản lý tập trung trên hệ thống EduHub.

**Acceptance Criteria:**
- **Given** Admin nhập tên CLB và mô tả không để trống, **When** tạo mới CLB, **Then** hệ thống cấp `Guid Id` duy nhất, lưu `CreatedAt` và khởi tạo danh sách thành viên rỗng.
- **Given** tên CLB hoặc mô tả bị bỏ trống/chỉ chứa khoảng trắng, **When** Admin lưu thông tin, **Then** hệ thống từ chối và báo lỗi yêu cầu nhập đủ thông tin bắt buộc.
- **Given** CLB đã được tạo thành công, **When** các nghiệp vụ khác (thêm thành viên, tạo sự kiện) tham chiếu đến CLB, **Then** dữ liệu nội bộ của CLB được bảo vệ bằng cơ chế encapsulation (không cho ghi đè trực tiếp property từ bên ngoài).

---

### US-08: Phê duyệt thành viên CLB
**As an** Admin, **I want** phê duyệt các yêu cầu đăng ký tham gia CLB và xác nhận đăng ký của sinh viên, **so that** chỉ những thành viên hợp lệ mới được chính thức thêm vào CLB và tham dự sự kiện.

**Acceptance Criteria:**
- **Given** hồ sơ sinh viên hợp lệ (`Member`) và chưa có mặt trong CLB, **When** Admin phê duyệt bằng `AddMember(member)`, **Then** sinh viên được thêm vào danh sách `Members` và `MemberCount()` tăng thêm 1.
- **Given** Admin phê duyệt một phiếu đăng ký sự kiện (`Registration`) ở trạng thái `Pending`, **When** gọi `Confirm()`, **Then** trạng thái phiếu chuyển thành `Confirmed`.
- **Given** phiếu đăng ký sự kiện đã ở trạng thái `Cancelled`, **When** Admin cố gắng gọi `Confirm()`, **Then** hệ thống chặn thao tác và ném `InvalidOperationException`.