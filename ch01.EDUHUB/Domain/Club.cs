
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một Câu lạc bộ sinh viên trong hệ thống EduHub.
/// </summary>
public class Club
{
    /// <summary>
    /// Mã định danh duy nhất của CLB (PK).
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Tên Câu lạc bộ.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Mô tả mục đích và hoạt động của CLB.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Thời điểm tạo CLB trên hệ thống.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Danh sách thành viên thuộc CLB.
    /// </summary>
    public List<Member> Members { get; private set; }

    private Club(Guid id, string name, string description, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = createdAt;
        Members = new List<Member>();
    }

    /// <summary>
    /// Tạo mới một đối tượng <see cref="Club"/> kèm kiểm tra dữ liệu đầu vào.
    /// </summary>
    /// <param name="name">Tên CLB (không được để trống).</param>
    /// <param name="description">Mô tả CLB (không được để trống).</param>
    /// <returns>Thực thể <see cref="Club"/> vừa được tạo.</returns>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên CLB không được để trống.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Mô tả CLB không được để trống.", nameof(description));
        }

        return new Club(
            id: Guid.NewGuid(),
            name: name.Trim(),
            description: description.Trim(),
            createdAt: DateTime.Now
        );
    }

    /// <summary>
    /// Thêm một thành viên vào CLB, đảm bảo không bị trùng mã hoặc MSSV.
    /// </summary>
    /// <param name="member">Thành viên cần thêm.</param>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        bool isDuplicate = Members.Any(m =>
            m.Id == member.Id ||
            m.StudentCode.Equals(member.StudentCode, StringComparison.OrdinalIgnoreCase));

        if (isDuplicate)
        {
            throw new InvalidOperationException(
                $"Thành viên '{member.StudentCode}' đã tồn tại trong CLB '{Name}'.");
        }

        Members.Add(member);
    }

    /// <summary>
    /// Trả về tổng số lượng thành viên hiện tại của CLB.
    /// </summary>
    /// <returns>Số lượng thành viên.</returns>
    public int MemberCount() => Members.Count;
}