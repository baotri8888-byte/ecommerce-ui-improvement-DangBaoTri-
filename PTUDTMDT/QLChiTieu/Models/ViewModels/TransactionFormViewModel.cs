using System.ComponentModel.DataAnnotations;
using QLChiTieu.Models.Enums;

namespace QLChiTieu.Models.ViewModels;

public class TransactionFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề giao dịch.")]
    [StringLength(150, ErrorMessage = "Tiêu đề không được vượt quá 150 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số tiền.")]
    [Range(typeof(decimal), "0.01", "999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Số tiền phải lớn hơn 0.")]
    [Display(Name = "Số tiền")]
    public decimal? Amount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại giao dịch.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Loại giao dịch không hợp lệ.")]
    [Display(Name = "Loại giao dịch")]
    public TransactionType? Type { get; set; }

    [StringLength(100, ErrorMessage = "Danh mục không được vượt quá 100 ký tự.")]
    [Display(Name = "Danh mục")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày giao dịch.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày giao dịch")]
    public DateTime? TransactionDate { get; set; } = DateTime.Today;

    [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public IReadOnlyList<string> ExistingCategories { get; set; } = [];
    public IReadOnlyList<string> IncomeCategories { get; set; } = [];
    public IReadOnlyList<string> ExpenseCategories { get; set; } = [];
}
