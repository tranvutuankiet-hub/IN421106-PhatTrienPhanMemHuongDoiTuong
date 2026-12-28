using System;

namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một sự kiện do Câu lạc bộ tổ chức.
/// </summary>
public class Event
{
    /// <summary>
    /// Mã định danh duy nhất của sự kiện (PK).
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã Câu lạc bộ tổ chức sự kiện (FK -> Club.Id).
    /// </summary>
    public Guid ClubId { get; private set; }

    /// <summary>
    /// Tiêu đề sự kiện.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Ngày và giờ tổ chức sự kiện.
    /// </summary>
    public DateTime Date { get; private set; }

    /// <summary>
    /// Sức chứa tối đa của sự kiện (phải lớn hơn 0).
    /// </summary>
    public int Capacity { get; private set; }

    /// <summary>
    /// Cho biết sự kiện tổ chức trực tuyến (<c>true</c>) hay trực tiếp (<c>false</c>).
    /// </summary>
    public bool IsOnline { get; private set; }

    private Event(Guid id, Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = id;
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    /// <summary>
    /// Khởi tạo một sự kiện mới kèm kiểm tra hợp lệ các tham số.
    /// </summary>
    /// <param name="clubId">Mã CLB tổ chức (khác <see cref="Guid.Empty"/>).</param>
    /// <param name="title">Tiêu đề sự kiện (không được để trống).</param>
    /// <param name="date">Ngày giờ tổ chức hợp lệ.</param>
    /// <param name="capacity">Sức chứa tối đa (lớn hơn 0).</param>
    /// <param name="isOnline">Cờ xác định hình thức trực tuyến.</param>
    /// <returns>Thực thể <see cref="Event"/> vừa được tạo.</returns>
    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        if (clubId == Guid.Empty)
        {
            throw new ArgumentException("ClubId không hợp lệ.", nameof(clubId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));
        }

        if (date == default)
        {
            throw new ArgumentException("Ngày tổ chức sự kiện không hợp lệ.", nameof(date));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa sự kiện phải lớn hơn 0.");
        }

        return new Event(
            id: Guid.NewGuid(),
            clubId: clubId,
            title: title.Trim(),
            date: date,
            capacity: capacity,
            isOnline: isOnline
        );
    }

    /// <summary>
    /// Kiểm tra sự kiện còn chỗ trống hay không dựa trên số lượng đã đăng ký.
    /// </summary>
    /// <param name="registeredCount">Số lượng phiếu đăng ký hiện tại (không âm).</param>
    /// <returns><c>true</c> nếu vẫn còn chỗ; ngược lại <c>false</c>.</returns>
    public bool HasCapacity(int registeredCount)
    {
        if (registeredCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registeredCount), "Số lượng đã đăng ký không được âm.");
        }

        return registeredCount < Capacity;
    }
}