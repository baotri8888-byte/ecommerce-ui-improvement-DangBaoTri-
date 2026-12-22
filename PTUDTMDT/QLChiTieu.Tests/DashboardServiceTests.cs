using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;
using QLChiTieu.Services;
using QLChiTieu.Tests.Helpers;

namespace QLChiTieu.Tests;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetDashboardAsync_EmptyDatabase_ReturnsZeroState()
    {
        using var db = new TestDatabase();
        var service = new DashboardService(db.Context);

        var vm = await service.GetDashboardAsync(2026, 12);

        Assert.Equal(12, vm.SelectedMonth);
        Assert.Equal(2026, vm.SelectedYear);
        Assert.Equal(0m, vm.TotalIncome);
        Assert.Equal(0m, vm.TotalExpense);
        Assert.Equal(0m, vm.Balance);
        Assert.Equal(0, vm.TransactionCount);
        Assert.False(vm.HasMonthlyData);
        Assert.False(vm.HasYearlyData);
        Assert.False(vm.HasExpenseBreakdown);
        Assert.Equal(12, vm.MonthlyLabels.Count);
        Assert.All(vm.MonthlyIncome, v => Assert.Equal(0m, v));
        Assert.All(vm.MonthlyExpense, v => Assert.Equal(0m, v));
        Assert.Contains(DateTime.Today.Year, vm.AvailableYears);
    }

    [Fact]
    public async Task GetDashboardAsync_AggregatesSelectedMonthAndYearCorrectly()
    {
        using var db = new TestDatabase();
        db.Context.Transactions.AddRange(
            new Transaction
            {
                Title = "Lương T12",
                Amount = 15000000m,
                Type = TransactionType.Income,
                Category = "Lương",
                TransactionDate = new DateTime(2026, 12, 5)
            },
            new Transaction
            {
                Title = "Ăn trưa",
                Amount = 2500000m,
                Type = TransactionType.Expense,
                Category = "Ăn uống",
                TransactionDate = new DateTime(2026, 12, 10)
            },
            new Transaction
            {
                Title = "Hóa đơn điện",
                Amount = 1500000m,
                Type = TransactionType.Expense,
                Category = "Hóa đơn",
                TransactionDate = new DateTime(2026, 12, 15)
            },
            new Transaction
            {
                Title = "Thưởng T11",
                Amount = 5000000m,
                Type = TransactionType.Income,
                Category = "Thưởng",
                TransactionDate = new DateTime(2026, 11, 20)
            },
            new Transaction
            {
                Title = "Chi năm 2025",
                Amount = 999999m,
                Type = TransactionType.Expense,
                Category = "Khác",
                TransactionDate = new DateTime(2025, 12, 10)
            }
        );
        await db.Context.SaveChangesAsync();

        var service = new DashboardService(db.Context);
        var vm = await service.GetDashboardAsync(2026, 12);

        Assert.Equal(15000000m, vm.TotalIncome);
        Assert.Equal(4000000m, vm.TotalExpense);
        Assert.Equal(11000000m, vm.Balance);
        Assert.Equal(3, vm.TransactionCount);
        Assert.True(vm.HasMonthlyData);
        Assert.True(vm.HasYearlyData);
        Assert.True(vm.HasExpenseBreakdown);

        Assert.Equal(5000000m, vm.MonthlyIncome[10]); // T11 (index 10)
        Assert.Equal(15000000m, vm.MonthlyIncome[11]); // T12 (index 11)
        Assert.Equal(4000000m, vm.MonthlyExpense[11]); // T12 (index 11)
        Assert.Equal(0m, vm.MonthlyExpense[0]); // T1

        Assert.Equal(2, vm.ExpenseByCategory.Count);
        Assert.Equal("Ăn uống", vm.ExpenseByCategory[0].Category);
        Assert.Equal(2500000m, vm.ExpenseByCategory[0].Amount);
        Assert.Equal(62.5m, vm.ExpenseByCategory[0].Percentage);
        Assert.Equal("Hóa đơn", vm.ExpenseByCategory[1].Category);
        Assert.Equal(1500000m, vm.ExpenseByCategory[1].Amount);
        Assert.Equal(37.5m, vm.ExpenseByCategory[1].Percentage);

        Assert.Contains(2026, vm.AvailableYears);
        Assert.Contains(2025, vm.AvailableYears);
    }

    [Fact]
    public async Task GetDashboardAsync_GroupsUncategorizedAndCaseInsensitiveCategories()
    {
        using var db = new TestDatabase();
        db.Context.Transactions.AddRange(
            new Transaction
            {
                Title = "Chi 1",
                Amount = 100m,
                Type = TransactionType.Expense,
                Category = "Ăn uống",
                TransactionDate = new DateTime(2026, 12, 1)
            },
            new Transaction
            {
                Title = "Chi 2",
                Amount = 50m,
                Type = TransactionType.Expense,
                Category = "ăn uống",
                TransactionDate = new DateTime(2026, 12, 2)
            },
            new Transaction
            {
                Title = "Chi không danh mục",
                Amount = 50m,
                Type = TransactionType.Expense,
                Category = "   ",
                TransactionDate = new DateTime(2026, 12, 3)
            }
        );
        await db.Context.SaveChangesAsync();

        var service = new DashboardService(db.Context);
        var vm = await service.GetDashboardAsync(2026, 12);

        Assert.Equal(200m, vm.TotalExpense);
        Assert.Equal(2, vm.ExpenseByCategory.Count);
        Assert.Equal(150m, vm.ExpenseByCategory[0].Amount);
        Assert.Equal(75m, vm.ExpenseByCategory[0].Percentage);
        Assert.Equal("Chưa phân loại", vm.ExpenseByCategory[1].Category);
        Assert.Equal(50m, vm.ExpenseByCategory[1].Amount);
        Assert.Equal(25m, vm.ExpenseByCategory[1].Percentage);
    }

    [Fact]
    public async Task GetDashboardAsync_InvalidMonthOrYear_FallsBackSafely()
    {
        using var db = new TestDatabase();
        var service = new DashboardService(db.Context);

        var vm = await service.GetDashboardAsync(1800, 13);

        Assert.Equal(DateTime.Today.Year, vm.SelectedYear);
        Assert.Equal(DateTime.Today.Month, vm.SelectedMonth);
    }

    [Fact]
    public async Task GetDashboardAsync_RecentTransactions_LimitsToFiveNewestInMonth()
    {
        using var db = new TestDatabase();
        for (var day = 1; day <= 7; day++)
        {
            db.Context.Transactions.Add(new Transaction
            {
                Title = $"GD ngày {day}",
                Amount = day * 1000m,
                Type = TransactionType.Expense,
                Category = "Khác",
                TransactionDate = new DateTime(2026, 12, day)
            });
        }
        await db.Context.SaveChangesAsync();

        var service = new DashboardService(db.Context);
        var vm = await service.GetDashboardAsync(2026, 12);

        Assert.Equal(7, vm.TransactionCount);
        Assert.Equal(28000m, vm.TotalExpense);
        Assert.Equal(5, vm.RecentTransactions.Count);
        Assert.Equal("GD ngày 7", vm.RecentTransactions[0].Title);
        Assert.Equal("GD ngày 3", vm.RecentTransactions[4].Title);
    }
}
