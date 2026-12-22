using System.ComponentModel.DataAnnotations;

namespace QLChiTieu.Models.Enums;

public enum TransactionType
{
    [Display(Name = "Thu nhập")]
    Income = 1,

    [Display(Name = "Chi tiêu")]
    Expense = 2
}
