using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EduHub.Ch01.Domain;

// Hằng số tránh magic string/number trong luồng demo
const string Separator = "============================================================";
const string SubSeparator = "------------------------------------------------------------";
const string ClubName = "Tech Club";
const string ClubDescription = "Câu lạc bộ Công nghệ và Lập trình - Trường Đại học Đồng Tháp.";
const string EventTitle = "Workshop AI";
const int EventCapacity = 50;
const bool EventIsOnline = false;

Console.OutputEncoding = Encoding.UTF8;

var registrations = new List<Registration>();
var checkIns = new List<CheckIn>();

// BƯỚC 1: Tạo CLB "Tech Club"
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 1: TẠO CÂU LẠC BỘ");
var club = Club.Create(ClubName, ClubDescription);
Console.WriteLine($"Đã tạo CLB: {club.Name}");
Console.WriteLine($"Mô tả     : {club.Description}");
Console.WriteLine($"Mã CLB    : {club.Id}");
Console.WriteLine($"Ngày tạo  : {club.CreatedAt:dd/MM/yyyy HH:mm:ss}");

// BƯỚC 2: Thêm 3 thành viên vào CLB
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 2: THÊM 3 THÀNH VIÊN VÀO CLB");
var member1 = Member.Create("Nguyễn An", "an.nguyen@dthu.edu.vn", "0024410001");
var member2 = Member.Create("Trần Bình", "binh.tran@dthu.edu.vn", "0024410002");
var member3 = Member.Create("Lê Chi", "chi.le@dthu.edu.vn", "0024410003");

club.AddMember(member1);
club.AddMember(member2);
club.AddMember(member3);

foreach (Member m in club.Members)
{
    Console.WriteLine($"- {m.Name} | MSSV: {m.StudentCode} | Email: {m.Email} | Hoạt động: {m.IsActive()}");
}
Console.WriteLine($"Tổng số thành viên CLB '{club.Name}': {club.MemberCount()}");

// BƯỚC 3: Tạo 1 sự kiện cho CLB
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 3: TẠO SỰ KIỆN CHO CLB");
var eventDate = new DateTime(2027, 1, 15, 8, 30, 0);
var workshopEvent = Event.Create(club.Id, EventTitle, eventDate, EventCapacity, EventIsOnline);
string eventFormat = workshopEvent.IsOnline ? "Trực tuyến" : "Trực tiếp";

Console.WriteLine($"Sự kiện   : {workshopEvent.Title}");
Console.WriteLine($"Mã SK     : {workshopEvent.Id}");
Console.WriteLine($"Thuộc CLB : {club.Name} ({workshopEvent.ClubId})");
Console.WriteLine($"Thời gian : {workshopEvent.Date:dd/MM/yyyy HH:mm}");
Console.WriteLine($"Sức chứa  : {workshopEvent.Capacity} | Hình thức: {eventFormat}");

// BƯỚC 4: 2 thành viên đăng ký sự kiện (Pending -> Confirmed)
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 4: ĐĂNG KÝ SỰ KIỆN VÀ XÁC NHẬN (PENDING -> CONFIRMED)");
var registrants = new List<Member> { member1, member2 };

foreach (Member m in registrants)
{
    int activeCount = registrations.Count(r => r.Status != RegistrationStatus.Cancelled);
    if (!workshopEvent.HasCapacity(activeCount))
    {
        throw new InvalidOperationException($"Sự kiện '{workshopEvent.Title}' đã hết chỗ.");
    }

    var reg = Registration.Create(m.Id, workshopEvent.Id);
    Console.WriteLine($"- {m.Name} tạo phiếu {reg.Id} | Trạng thái ban đầu: {reg.Status}");

    reg.Confirm();
    Console.WriteLine($"  -> Đã xác nhận | Trạng thái mới: {reg.Status}");

    registrations.Add(reg);
}

// BƯỚC 5: 1 thành viên thực hiện check-in
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 5: CHECK-IN TẠI SỰ KIỆN");
Registration firstRegistration = registrations[0];
bool alreadyCheckedIn = checkIns.Any(c => c.RegistrationId == firstRegistration.Id);

if (firstRegistration.Status == RegistrationStatus.Confirmed && !alreadyCheckedIn)
{
    var checkIn = CheckIn.Create(firstRegistration.Id, CheckInMethod.QrCode);
    checkIns.Add(checkIn);
    Console.WriteLine($"Thành viên check-in: {member1.Name} ({member1.StudentCode})");
    Console.WriteLine(checkIn.Summary());
}

// BƯỚC 6: In báo cáo tham dự
Console.WriteLine(Separator);
Console.WriteLine($"BƯỚC 6: BÁO CÁO THAM DỰ - {workshopEvent.Title.ToUpperInvariant()}");
Dictionary<Guid, Member> memberById = club.Members.ToDictionary(m => m.Id, m => m);
Dictionary<Guid, Registration> regById = registrations.ToDictionary(r => r.Id, r => r);

int confirmedCount = registrations.Count(r => r.Status == RegistrationStatus.Confirmed);
Console.WriteLine($"Tổng số phiếu đăng ký : {registrations.Count} (Confirmed: {confirmedCount})");
Console.WriteLine($"Tổng số lượt check-in : {checkIns.Count}");
Console.WriteLine(SubSeparator);

Console.WriteLine("Danh sách sinh viên đã đăng ký:");
foreach (Registration reg in registrations)
{
    string memberDisplay = memberById.TryGetValue(reg.MemberId, out Member? m)
        ? $"{m.Name} ({m.StudentCode})"
        : reg.MemberId.ToString();
    Console.WriteLine($"  - {memberDisplay} | Trạng thái: {reg.Status}");
}

Console.WriteLine("Danh sách sinh viên đã check-in:");
foreach (CheckIn ci in checkIns)
{
    if (regById.TryGetValue(ci.RegistrationId, out Registration? reg)
        && memberById.TryGetValue(reg.MemberId, out Member? m))
    {
        Console.WriteLine($"  - {m.Name} ({m.StudentCode}) | {ci.Summary()}");
    }
}

// BƯỚC 7: Kiểm thử vi phạm luật nghiệp vụ (Confirm phiếu đã hủy)
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 7: KIỂM THỬ VI PHẠM LUẬT NGHIỆP VỤ (CONFIRM PHIẾU ĐÃ HỦY)");
var cancelledRegistration = Registration.Create(member3.Id, workshopEvent.Id);
cancelledRegistration.Cancel();
Console.WriteLine($"Phiếu của {member3.Name} đang ở trạng thái: {cancelledRegistration.Status}");

try
{
    Console.WriteLine("Thử gọi Confirm() trên phiếu đã hủy...");
    cancelledRegistration.Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Đã bắt lỗi InvalidOperationException]: {ex.Message}");
}

Console.WriteLine(Separator);
Console.WriteLine("HOÀN TẤT DEMO CH01 - EDUHUB");