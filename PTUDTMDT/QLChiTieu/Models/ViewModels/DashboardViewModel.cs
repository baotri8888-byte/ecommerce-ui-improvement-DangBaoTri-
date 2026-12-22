using QLChiTieu.Models.Entities;

namespace QLChiTieu.Models.ViewModels;

public class CategoryBreakdownItem
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}

public class DashboardViewModel
{
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }
    public IReadOnlyList<int> AvailableYears { get; set; } = [];

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public int TransactionCount { get; set; }

    public IReadOnlyList<string> MonthlyLabels { get; set; } = [];
    public IReadOnlyList<decimal> MonthlyIncome { get; set; } = [];
    public IReadOnlyList<decimal> MonthlyExpense { get; set; } = [];

    public IReadOnlyList<CategoryBreakdownItem> ExpenseByCategory { get; set; } = [];
    public IReadOnlyList<Transaction> RecentTransactions { get; set; } = [];

    public bool HasMonthlyData => TransactionCount > 0;
    public bool HasYearlyData => MonthlyIncome.Any(v => v > 0) || MonthlyExpense.Any(v => v > 0);
    public bool HasExpenseBreakdown => ExpenseByCategory.Count > 0;

    public DateTime MonthStartDate => new(SelectedYear, SelectedMonth, 1);
    public DateTime MonthEndDate => MonthStartDate.AddMonths(1).AddDays(-1);
}
