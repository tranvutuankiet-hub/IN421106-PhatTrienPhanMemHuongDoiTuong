# Class Diagram – EduHub Domain

```mermaid
classDiagram
    direction LR

    class Club {
        +Guid Id [PK]
        +string Name
        +string Description
        +DateTime CreatedAt
        +List~Member~ Members
        -Club(Guid id, string name, string description, DateTime createdAt)
        +Create(string name, string description) Club$
        +AddMember(Member member) void
        +MemberCount() int
    }

    class Member {
        +Guid Id [PK]
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        -Member(Guid id, string name, string email, string studentCode, DateTime joinedAt)
        +Create(string name, string email, string studentCode) Member$
        +IsActive() bool
    }

    class Event {
        +Guid Id [PK]
        +Guid ClubId [FK]
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        -Event(Guid id, Guid clubId, string title, DateTime date, int capacity, bool isOnline)
        +Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline) Event$
        +HasCapacity(int registeredCount) bool
    }

    class Registration {
        +Guid Id [PK]
        +Guid MemberId [FK]
        +Guid EventId [FK]
        +DateTime RegisteredAt
        +string Status
        -Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt, string status)
        +Create(Guid memberId, Guid eventId) Registration$
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id [PK]
        +Guid RegistrationId [FK]
        +DateTime CheckedInAt
        +string Method
        -CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
        +Create(Guid registrationId, string method) CheckIn$
        +Summary() string
    }

    class RegistrationStatus {
        <<static>>
        +const string Pending = "Pending"
        +const string Confirmed = "Confirmed"
        +const string Cancelled = "Cancelled"
    }

    class CheckInMethod {
        <<static>>
        +const string QrCode = "QR"
        +const string Manual = "Manual"
        +const string Online = "Online"
    }

    Club "*" o-- "*" Member : có thành viên / tham gia
    Club "1" --> "*" Event : tổ chức (ClubId)
    Member "1" --> "*" Registration : đăng ký (MemberId)
    Event "1" --> "*" Registration : có (EventId)
    Registration "1" --> "0..1" CheckIn : ghi nhận (RegistrationId)
    Registration ..> RegistrationStatus : dùng hằng số
    CheckIn ..> CheckInMethod : dùng hằng số