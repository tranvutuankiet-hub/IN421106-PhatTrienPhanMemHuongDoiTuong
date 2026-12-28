using System;

namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một thành viên sinh viên tham gia Câu lạc bộ trong hệ thống EduHub.
/// </summary>
public class Member
{
    /// <summary>
    /// Mã định danh duy nhất của thành viên (PK).
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Họ và tên sinh viên.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Địa chỉ email liên hệ của sinh viên.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Mã số sinh viên (MSSV).
    /// </summary>
    public string StudentCode { get; private set; }

    /// <summary>
    /// Thời điểm sinh viên tham gia.
    /// </summary>
    public DateTime JoinedAt { get; private set; }

    private Member(Guid id, string name, string email, string studentCode, DateTime joinedAt)
    {
        Id = id;
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = joinedAt;
    }

    /// <summary>
    /// Khởi tạo một đối tượng <see cref="Member"/> mới kèm kiểm tra hợp lệ dữ liệu đầu vào.
    /// </summary>
    /// <param name="name">Họ tên sinh viên (không được để trống).</param>
    /// <param name="email">Email hợp lệ có chứa ký tự '@'.</param>
    /// <param name="studentCode">Mã số sinh viên (không được để trống).</param>
    /// <returns>Thực thể <see cref="Member"/> vừa được tạo.</returns>
    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email không được để trống.", nameof(email));
        }

        string trimmedEmail = email.Trim();
        string[] emailParts = trimmedEmail.Split('@');
        if (trimmedEmail.Contains(' ') ||
            emailParts.Length != 2 ||
            string.IsNullOrWhiteSpace(emailParts[0]) ||
            string.IsNullOrWhiteSpace(emailParts[1]))
        {
            throw new ArgumentException("Email không hợp lệ (phải có đúng dạng ten@mien).", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(studentCode))
        {
            throw new ArgumentException("Mã số sinh viên không được để trống.", nameof(studentCode));
        }

        return new Member(
            id: Guid.NewGuid(),
            name: name.Trim(),
            email: trimmedEmail,
            studentCode: studentCode.Trim(),
            joinedAt: DateTime.Now
        );
    }

    /// <summary>
    /// Kiểm tra thành viên có đang ở trạng thái hoạt động hợp lệ hay không.
    /// </summary>
    /// <returns><c>true</c> nếu thông tin thành viên hợp lệ và đã đến ngày tham gia; ngược lại <c>false</c>.</returns>
    public bool IsActive()
    {
        return JoinedAt <= DateTime.Now
               && !string.IsNullOrWhiteSpace(Email)
               && !string.IsNullOrWhiteSpace(StudentCode);
    }
}