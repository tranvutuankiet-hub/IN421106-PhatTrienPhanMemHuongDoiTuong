# Phân tích SOLID trong `ClubManager.cs` g?c

Các s? dòng d??i ?ây là s? dòng trong b?n g?c `ClubManager.cs` ???c dùng làm legacy baseline.

| V? trí/ph??ng th?c g?c | Nguyên lý | Vi ph?m và h?u qu? th?c t? | Refactor t??ng ?ng trong `EduHub.Ch02` |
| --- | --- | --- | --- |
| `CreateClub`, dòng 35–48 (??c bi?t 38–48) | **S — Single Responsibility** | M?t ph??ng th?c v?a ki?m tra tên (38–41), t?o và l?u CLB vào collection (43–45), v?a ghi file log (47–48). Các thay ??i quy t?c tên, l?u tr? ho?c logging ??u bu?c s?a cùng ph??ng th?c; unit test ph?i ph? thu?c nhi?u trách nhi?m cùng lúc. | Quy t?c tên chuy?n vào `Domain/Club.cs` (`Club` constructor/`Rename`); use case t?o CLB n?m trong `Services/ClubService.cs`; l?u qua `IClubRepository`. Logging ???c tách thành `IAppLogger` và decorator `LoggingClubRepository`. |
| `CreateClub`, dòng 47–48; cùng ki?u ghi file ? `AddMemberToClub` dòng 78–79, `CreateEvent` dòng 94 và `PrintClubReport` dòng 110–112 | **D — Dependency Inversion** | Business logic g?i tr?c ti?p `File.AppendAllText` và ph? thu?c ???ng d?n `_logFilePath` (dòng 32). Không th? thay file logger b?ng console logger hay test double mà không s?a các ph??ng th?c nghi?p v?; l?i I/O c?ng n?m ngay trong lu?ng use case. | `IAppLogger` tách abstraction logging (`Logging/IAppLogger.cs`); `ConsoleLogger`/`FileLogger` là implementation. `LoggingClubRepository` b?c `IClubRepository` và ghi `[repo]` mà không s?a repository g?c. `Program.cs` ráp các dependency c? th?. |
| `CreateClub`, dòng 50–63 | **O — Open/Closed** | Chu?i `if/else` phân lo?i Gmail, Yahoo và generic (52–63) g?n logic ch?n kênh/th?c hi?n thông báo vào ph??ng th?c t?o CLB. Mu?n thêm SMS/Slack ho?c ??i nhà cung c?p ph?i s?a ph??ng th?c này, t?ng nguy c? làm h?ng lu?ng t?o CLB. | `Notifications/NotificationServiceFactory.cs` t?o service theo `NotificationChannel`; các implementation Email/Sms/Slack riêng. Quy trình t?o CLB không ch?a switch theo lo?i notification. |
| `AddMemberToClub`, dòng 67–83 | **S — Single Responsibility** | Ph??ng th?c tìm CLB, ki?m tra gi?i h?n thành viên (69–73), t?o/l?u member (75–76), ghi file (78–79), r?i g?i welcome email và Slack notification (81–83). Nh?ng trách nhi?m có lý do thay ??i khác nhau b? ghép vào m?t ph??ng th?c. | Entity và invariant thành viên ???c ??t trong `Domain/Member.cs` và `Club.AddMember`; persistence có `IMemberRepository`/`IClubRepository`; logging và notification ???c tách kh?i domain. Composition n?m trong `Program.cs`. Workspace hi?n ch?a có `MemberService`, nên không kh?ng ??nh use case thêm thành viên ?ã ???c chuy?n thành service riêng. |
| `CreateEvent`, dòng 88–98 | **S — Single Responsibility** và **O — Open/Closed** | Ph??ng th?c v?a tìm CLB/t?o s? ki?n, ghi log (94), v?a l?p toàn b? member ?? g?i email (96–97). Thêm observer/kênh thông báo ho?c thay cách g?i bu?c ch?nh s?a logic t?o s? ki?n; ph??ng th?c c?ng tr?c ti?p bi?t cách tìm ng??i nh?n. | `Services/EventService.cs` ki?m tra CLB, t?o và l?u `Event`, sau ?ó phát s? ki?n cho các observer ?ã ??ng ký. `Notifications/IEventObserver.cs`, `LogNotifier` và `EmailNotifier` ??m nhi?m ph?n ?ng khi s? ki?n ???c t?o; `Program.cs` ??ng ký observer. |
| `PrintClubReport`, dòng 103–112 | **S — Single Responsibility** và **O — Open/Closed** | Ph??ng th?c t?ng h?p d? li?u, ??nh d?ng/in report qua `Console.WriteLine` (105–109), ??ng th?i ghi log ra file (110–112). Thêm CSV ho?c thay ??u ra bu?c s?a method hi?n t?i; report còn g?n v?i console và filesystem nên khó ki?m th? ??c l?p. | `Services/ReportService.cs` nh?n `IReportStrategy`; `ConsoleReportStrategy` và `CsvReportStrategy` ?óng gói các cách t?o report. Logging có abstraction riêng thay vì ghi file trong logic report. |

## Nguyên lý không k?t lu?n t? file g?c

Không ghi nh?n vi ph?m **L — Liskov Substitution** c? th? trong `ClubManager.cs`: file này không khai báo k? th?a hay tri?n khai abstraction/subtype nào ?? xác ??nh m?t subtype vi ph?m h?p ??ng thay th?. Không nên gán LSP ch? vì class có thi?t k? monolithic.

## Ranh gi?i sau refactor

- `Domain/`: `Club`, `Member`, `Event` và invariant c?a entity.
- `Repositories/`: abstraction và l?u tr?; `LoggingClubRepository` áp d?ng Decorator.
- `Logging/`: `IAppLogger`, `ConsoleLogger`, `FileLogger`.
- `Notifications/`: Factory cho Email/Sms/Slack và Observer cho s? ki?n.
- `Services/`: `ClubService`, `EventService`, `ReportService`; report thay th? ???c qua Strategy.
- `Program.cs`: composition root duy nh?t, n?i kh?i t?o và n?i các implementation.
