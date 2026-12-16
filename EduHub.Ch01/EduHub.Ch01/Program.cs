// See https://aka.ms/new-console-template for more information
using EduHub.Ch01.Domain;

namespace EduHub.Ch01;

/// <summary>
/// Chạy kịch bản minh họa quản lý câu lạc bộ và sự kiện EduHub.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== EduHub — Quản lý CLB & Sự kiện sinh viên ===");

        Console.WriteLine("\nBước 1: Tạo câu lạc bộ");
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ dành cho sinh viên.");
        Console.WriteLine($"Đã tạo: {club.Name}");

        Console.WriteLine("\nBước 2: Thêm thành viên");
        var members = new[]
        {
            Member.Create("Nguyễn An", "an@example.com"),
            Member.Create("Trần Bình", "binh@example.com"),
            Member.Create("Lê Chi", "chi@example.com")
        };

        foreach (var member in members)
        {
            club.AddMember(member);
            Console.WriteLine($"Đã thêm: {member.FullName} ({member.Email})");
        }

        Console.WriteLine("\nBước 3: Tạo sự kiện");
        var eduEvent = EduHub.Ch01.Domain.Event.Create(
            club.Id,
            "Workshop AI",
            50,
            DateTimeOffset.Now.AddDays(7));
        Console.WriteLine($"Đã tạo: {eduEvent.Title} — sức chứa {eduEvent.Capacity}");

        Console.WriteLine("\nBước 4: Đăng ký tham gia");
        var registrations = members.Take(2).Select(eduEvent.Register).ToArray();
        foreach (var registration in registrations)
        {
            Console.WriteLine($"{registration.MemberId}: {registration.Status}");
        }

        Console.WriteLine("\nBước 5: Ban CLB xác nhận đăng ký");
        foreach (var registration in registrations)
        {
            registration.Confirm();
            Console.WriteLine($"{registration.MemberId}: Pending -> {registration.Status}");
        }

        Console.WriteLine("\nBước 6: Thành viên đầu tiên check-in qua QR");
        var checkIn = CheckIn.Create(registrations[0].Id, "QR");
        Console.WriteLine($"Đã check-in lúc {checkIn.CheckedInAt:dd/MM/yyyy HH:mm} bằng {checkIn.Method}.");

        Console.WriteLine("\nBước 7: Báo cáo tổng hợp");
        Console.WriteLine($"CLB: {club.Name} — {club.Members.Count} thành viên");
        Console.WriteLine($"Sự kiện: {eduEvent.Title} — {eduEvent.Registrations.Count}/{eduEvent.Capacity} đăng ký");
        foreach (var member in members)
        {
            var registration = eduEvent.Registrations.SingleOrDefault(r => r.MemberId == member.Id);
            var checkInStatus = registration?.Id == checkIn.RegistrationId ? "Đã check-in (QR)" : "Chưa check-in";
            Console.WriteLine($"- {member.FullName}: {registration?.Status.ToString() ?? "Chưa đăng ký"}; {checkInStatus}");
        }

        Console.WriteLine("\nBước 8: Kiểm tra vi phạm nghiệp vụ");
        try
        {
            registrations[0].Cancel();
            Console.WriteLine($"Đã hủy đăng ký: {registrations[0].Status}");
            registrations[0].Confirm();
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Lỗi nghiệp vụ: Chỉ có thể xác nhận đăng ký đang chờ.");
        }
    }
}
