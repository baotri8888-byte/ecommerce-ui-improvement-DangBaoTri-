using System.ComponentModel.DataAnnotations;
using QLChiTieu.Models.Enums;

namespace QLChiTieu.Models.Entities;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự.")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại danh mục.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Loại danh mục không hợp lệ.")]
    [Display(Name = "Loại")]
    public TransactionType Type { get; set; }

    [StringLength(250, ErrorMessage = "Mô tả không được vượt quá 250 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Mặc định")]
    public bool IsDefault { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;
}
