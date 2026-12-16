// See https://aka.ms/new-console-template for more information
using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var logger = new ConsoleLogger();
IClubRepository clubRepository = new LoggingClubRepository(new InMemoryClubRepository(), logger);
var eventRepository = new InMemoryEventRepository();
var memberRepository = new InMemoryMemberRepository();
var clubService = new ClubService(clubRepository);
var eventService = new EventService(eventRepository, clubRepository);
var notificationFactory = new NotificationServiceFactory(logger);

Console.WriteLine("=== 1. Tạo CLB ===");
var club = clubService.CreateClub("CLB Lập trình EduHub");
var member = new Member("An", "an@example.com");
club.AddMember(member);
memberRepository.Add(member);
Console.WriteLine($"Đã tạo: {club.Name} (thành viên: {club.Members.Count})");

Console.WriteLine("\n=== 2. Observer: tạo sự kiện và tự động thông báo ===");
eventService.AddObserver(new LogNotifier(logger));
eventService.AddObserver(new EmailNotifier(logger, "members@eduhub.example"));
eventService.CreateEvent(club.Id, "Buổi sinh hoạt SOLID", DateTimeOffset.Now.AddDays(7));

Console.WriteLine("\n=== 3. Strategy: báo cáo Console và CSV ===");
_ = new ReportService(new ConsoleReportStrategy()).Generate(clubService.GetClubs());
var csv = new ReportService(new CsvReportStrategy()).Generate(clubService.GetClubs());
Console.WriteLine(csv);

Console.WriteLine("\n=== 4. Factory: Email / Sms / Slack ===");
foreach (var channel in Enum.GetValues<NotificationChannel>())
    notificationFactory.Create(channel).Send("user@example.com", "EduHub có sự kiện mới.");

Console.WriteLine("\n=== 5. Kiểm tra dữ liệu lỗi ===");
try
{
    _ = new Club(" ");
}
catch (ArgumentException exception)
{
    Console.WriteLine($"Dữ liệu bị từ chối đúng như mong đợi: {exception.Message}");
}
