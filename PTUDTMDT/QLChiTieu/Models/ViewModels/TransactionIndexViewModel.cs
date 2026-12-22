using System.ComponentModel.DataAnnotations;
using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;

namespace QLChiTieu.Models.ViewModels;

public class TransactionIndexViewModel
{
    public string? Keyword { get; set; }
    public TransactionType? Type { get; set; }
    public string? Category { get; set; }

    [DataType(DataType.Date)]
    public DateTime? FromDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? ToDate { get; set; }

    public IReadOnlyList<Transaction> Transactions { get; set; } = [];
    public IReadOnlyList<string> ExistingCategories { get; set; } = [];

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
}
