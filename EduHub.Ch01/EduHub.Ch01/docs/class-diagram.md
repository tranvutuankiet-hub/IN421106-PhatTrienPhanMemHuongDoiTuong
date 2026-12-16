# Class Diagram — EduHub

S? ?? th? hi?n n?m th?c th? mi?n và các quan h? gi?a chúng. `RegistrationStatus` là ki?u li?t kê tr?ng thái, không ph?i th?c th?.

```mermaid
classDiagram
    class Club {
        +Guid Id
        +string Name
        +string Description
        +IReadOnlyList~Member~ Members
        +Create(name, description) Club
        +AddMember(member) void
    }

    class Member {
        +Guid Id
        +string FullName
        +string Email
        +DateTimeOffset CreatedAt
        +Create(fullName, email) Member
    }

    class Event {
        +Guid Id
        +Guid ClubId
        +string Title
        +int Capacity
        +DateTimeOffset StartTime
        +IReadOnlyList~Registration~ Registrations
        +Create(clubId, title, capacity, startTime) Event
        +Register(member) Registration
    }

    class Registration {
        +Guid Id
        +Guid EventId
        +Guid MemberId
        +RegistrationStatus Status
        +Create(eventId, memberId) Registration
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id
        +Guid RegistrationId
        +string Method
        +DateTimeOffset CheckedInAt
        +Create(registrationId, method) CheckIn
    }

    class RegistrationStatus {
        <<enumeration>>
        Pending
        Confirmed
        Cancelled
    }

    Club "1" o-- "0..*" Member : qu?n lý
    Club "1" --> "0..*" Event : t? ch?c
    Event "1" o-- "0..*" Registration : nh?n ??ng ký
    Member "1" --> "0..*" Registration : ??ng ký
    Registration "1" --> "0..1" CheckIn : ghi nh?n check-in
    Registration --> RegistrationStatus : có tr?ng thái
```
