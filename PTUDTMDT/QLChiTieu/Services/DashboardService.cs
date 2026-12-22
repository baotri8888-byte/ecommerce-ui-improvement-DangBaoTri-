using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public class DashboardService(AppDbContext dbContext) : IDashboardService
{
    private const string UncategorizedLabel = "Chưa phân loại";
    private const int RecentTransactionsLimit = 5;

    public async Task<DashboardViewModel> GetDashboardAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var selectedYear = year is >= 1900 and <= 2100 ? year.Value : today.Year;
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : today.Month;

        var dbYears = await dbContext.Transactions
            .AsNoTracking()
            .Select(t => t.TransactionDate.Year)
            .Distinct()
            .ToListAsync(cancellationToken);

        var availableYears = dbYears
            .Append(today.Year)
            .Append(selectedYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        var yearStart = new DateTime(selectedYear, 1, 1);
        var yearEndExclusive = yearStart.AddYears(1);

        var yearTransactions = await dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.TransactionDate >= yearStart && t.TransactionDate < yearEndExclusive)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

        var monthTransactions = yearTransactions
            .Where(t => t.TransactionDate.Month == selectedMonth)
            .ToList();

        // Aggregate decimal values in C# because SQLite stores decimal columns as TEXT.
        var totalIncome = monthTransactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var monthlyLabels = Enumerable.Range(1, 12)
            .Select(m => $"T{m}")
            .ToList();

        var monthlyIncome = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.TransactionDate.Month == m && t.Type == TransactionType.Income)
                .Sum(t => t.Amount))
            .ToList();

        var monthlyExpense = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.TransactionDate.Month == m && t.Type == TransactionType.Expense)
                .Sum(t => t.Amount))
            .ToList();

        var expenseByCategory = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(
                t => string.IsNullOrWhiteSpace(t.Category) ? UncategorizedLabel : t.Category.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var amount = g.Sum(t => t.Amount);
                var percentage = totalExpense > 0
                    ? Math.Round(amount / totalExpense * 100m, 1)
                    : 0m;

                return new CategoryBreakdownItem
                {
                    Category = g.Key,
                    Amount = amount,
                    Percentage = percentage
                };
            })
            .OrderByDescending(item => item.Amount)
            .ToList();

        return new DashboardViewModel
        {
            SelectedMonth = selectedMonth,
            SelectedYear = selectedYear,
            AvailableYears = availableYears,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            TransactionCount = monthTransactions.Count,
            MonthlyLabels = monthlyLabels,
            MonthlyIncome = monthlyIncome,
            MonthlyExpense = monthlyExpense,
            ExpenseByCategory = expenseByCategory,
            RecentTransactions = monthTransactions.Take(RecentTransactionsLimit).ToList()
        };
    }
}
