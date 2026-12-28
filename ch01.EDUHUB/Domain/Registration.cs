using System;

namespace EduHub.Ch01.Domain;

/// <summary>
/// Tập hằng số định nghĩa các trạng thái hợp lệ của phiếu đăng ký sự kiện.
/// </summary>
public static class RegistrationStatus
{
    /// <summary>Phiếu đăng ký đang chờ xác nhận.</summary>
    public const string Pending = "Pending";

    /// <summary>Phiếu đăng ký đã được xác nhận.</summary>
    public const string Confirmed = "Confirmed";

    /// <summary>Phiếu đăng ký đã bị hủy.</summary>
    public const string Cancelled = "Cancelled";
}

/// <summary>
/// Đại diện cho phiếu đăng ký của thành viên tham dự sự kiện (bảng nối Member - Event).
/// </summary>
public class Registration
{
    /// <summary>
    /// Mã định danh duy nhất của phiếu đăng ký (PK).
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã thành viên đăng ký (FK -> Member.Id).
    /// </summary>
    public Guid MemberId { get; private set; }

    /// <summary>
    /// Mã sự kiện được đăng ký (FK -> Event.Id).
    /// </summary>
    public Guid EventId { get; private set; }

    /// <summary>
    /// Thời điểm tạo phiếu đăng ký.
    /// </summary>
    public DateTime RegisteredAt { get; private set; }

    /// <summary>
    /// Trạng thái phiếu đăng ký (dùng hằng số từ <see cref="RegistrationStatus"/>).
    /// </summary>
    public string Status { get; private set; }

    private Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt, string status)
    {
        Id = id;
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = registeredAt;
        Status = status;
    }

    /// <summary>
    /// Tạo phiếu đăng ký mới ở trạng thái <see cref="RegistrationStatus.Pending"/>.
    /// </summary>
    /// <param name="memberId">Mã thành viên (khác <see cref="Guid.Empty"/>).</param>
    /// <param name="eventId">Mã sự kiện (khác <see cref="Guid.Empty"/>).</param>
    /// <returns>Thực thể <see cref="Registration"/> mới.</returns>
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException("MemberId không hợp lệ.", nameof(memberId));
        }

        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("EventId không hợp lệ.", nameof(eventId));
        }

        return new Registration(
            id: Guid.NewGuid(),
            memberId: memberId,
            eventId: eventId,
            registeredAt: DateTime.Now,
            status: RegistrationStatus.Pending
        );
    }

    /// <summary>
    /// Xác nhận phiếu đăng ký, chuyển trạng thái sang <see cref="RegistrationStatus.Confirmed"/>.
    /// </summary>
    public void Confirm()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("Không thể xác nhận phiếu đăng ký đã bị hủy.");
        }

        if (Status == RegistrationStatus.Confirmed)
        {
            throw new InvalidOperationException("Phiếu đăng ký đã được xác nhận trước đó.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>
    /// Hủy phiếu đăng ký, chuyển trạng thái sang <see cref="RegistrationStatus.Cancelled"/>.
    /// </summary>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("Phiếu đăng ký đã bị hủy trước đó.");
        }

        Status = RegistrationStatus.Cancelled;
    }
}