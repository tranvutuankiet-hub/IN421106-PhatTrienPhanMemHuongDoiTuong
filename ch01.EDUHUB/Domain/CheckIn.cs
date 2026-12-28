using System;
using System.Collections.Generic;

namespace EduHub.Ch01.Domain;

/// <summary>
/// Tập hằng số định nghĩa các hình thức điểm danh (check-in) hợp lệ.
/// </summary>
public static class CheckInMethod
{
    /// <summary>Điểm danh bằng mã QR.</summary>
    public const string QrCode = "QR";

    /// <summary>Điểm danh thủ công bởi Ban CLB.</summary>
    public const string Manual = "Manual";

    /// <summary>Điểm danh trực tuyến.</summary>
    public const string Online = "Online";
}

/// <summary>
/// Đại diện cho bản ghi điểm danh của một phiếu đăng ký tại sự kiện.
/// </summary>
public class CheckIn
{
    private static readonly Dictionary<string, string> ValidMethods =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [CheckInMethod.QrCode] = CheckInMethod.QrCode,
            [CheckInMethod.Manual] = CheckInMethod.Manual,
            [CheckInMethod.Online] = CheckInMethod.Online
        };

    /// <summary>
    /// Mã định danh duy nhất của bản ghi điểm danh (PK).
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã phiếu đăng ký tương ứng (FK -> Registration.Id).
    /// </summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>
    /// Thời điểm thực hiện điểm danh.
    /// </summary>
    public DateTime CheckedInAt { get; private set; }

    /// <summary>
    /// Hình thức điểm danh (dùng hằng số từ <see cref="CheckInMethod"/>).
    /// </summary>
    public string Method { get; private set; }

    private CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
    {
        Id = id;
        RegistrationId = registrationId;
        CheckedInAt = checkedInAt;
        Method = method;
    }

    /// <summary>
    /// Khởi tạo một bản ghi điểm danh mới cho phiếu đăng ký hợp lệ.
    /// </summary>
    /// <param name="registrationId">Mã phiếu đăng ký (khác <see cref="Guid.Empty"/>).</param>
    /// <param name="method">Hình thức điểm danh (<c>QR</c>, <c>Manual</c> hoặc <c>Online</c>).</param>
    /// <returns>Thực thể <see cref="CheckIn"/> vừa được tạo.</returns>
    public static CheckIn Create(Guid registrationId, string method)
    {
        if (registrationId == Guid.Empty)
        {
            throw new ArgumentException("RegistrationId không hợp lệ.", nameof(registrationId));
        }

        if (string.IsNullOrWhiteSpace(method))
        {
            throw new ArgumentException("Hình thức check-in không được để trống.", nameof(method));
        }

        string trimmedMethod = method.Trim();
        if (!ValidMethods.TryGetValue(trimmedMethod, out string? normalizedMethod))
        {
            throw new ArgumentException(
                $"Hình thức check-in '{trimmedMethod}' không hợp lệ. Chỉ chấp nhận: {string.Join(", ", ValidMethods.Values)}.",
                nameof(method));
        }

        return new CheckIn(
            id: Guid.NewGuid(),
            registrationId: registrationId,
            checkedInAt: DateTime.Now,
            method: normalizedMethod
        );
    }

    /// <summary>
    /// Trả về chuỗi mô tả ngắn gọn thông tin lần điểm danh.
    /// </summary>
    /// <returns>Chuỗi tóm tắt gồm mã phiếu đăng ký, hình thức và thời gian.</returns>
    public string Summary()
    {
        return $"[Check-In] Phiếu: {RegistrationId} | Hình thức: {Method} | Thời gian: {CheckedInAt:dd/MM/yyyy HH:mm:ss}";
    }
}