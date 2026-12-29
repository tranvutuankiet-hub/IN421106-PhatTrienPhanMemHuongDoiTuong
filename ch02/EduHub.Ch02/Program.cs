using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory factory = new NotificationServiceFactory();
INotificationService emailNotifier = factory.Create(NotificationChannel.Email);
IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);

var clubService = new ClubService(clubRepo, emailNotifier, logger);
var eventService = new EventService(clubRepo);
var reportService = new ReportService();

Console.WriteLine("== 1. Tạo CLB (Decorator + DI) ==");
var club = clubService.CreateClub("Tech Club", "CLB Công nghệ", "a@student.dthu.edu.vn");

Console.WriteLine("\n== 2. Observer: tạo sự kiện -> 2 observer được báo ==");
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(emailNotifier, "a@student.dthu.edu.vn"));
var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 12, 30));

var m1 = Guid.NewGuid();
var m2 = Guid.NewGuid();
ev.Register(m1);
ev.Register(m2);
ev.CheckIn(m1);

Console.WriteLine("\n== 3. Strategy: báo cáo CSV ==");
var stats = new List<ClubStat> { new(club.Name, 2, 1, 2, 1) };
Console.WriteLine(reportService.Generate(stats, new CsvReportStrategy()));

Console.WriteLine("\n== 4. Factory: tạo kênh thông báo theo yêu cầu ==");
foreach (var channel in Enum.GetValues<NotificationChannel>())
    factory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}"); Console.WriteLine("Hello, World!");
