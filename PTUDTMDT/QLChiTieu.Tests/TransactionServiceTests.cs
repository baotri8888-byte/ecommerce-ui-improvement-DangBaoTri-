using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;
using QLChiTieu.Services;
using QLChiTieu.Tests.Helpers;

namespace QLChiTieu.Tests;

public class TransactionServiceTests
{
    [Fact]
    public async Task Create_GetById_Update_Delete_WorkEndToEnd()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);

        var created = await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "  Lương tháng 12  ",
            Amount = 15000000.50m,
            Type = TransactionType.Income,
            Category = "  Thu nhập chính  ",
            TransactionDate = new DateTime(2026, 12, 5, 14, 30, 0),
            Note = "   "
        });

        Assert.True(created.Id > 0);
        Assert.Equal("Lương tháng 12", created.Title);
        Assert.Equal("Thu nhập chính", created.Category);
        Assert.Null(created.Note);
        Assert.Equal(new DateTime(2026, 12, 5), created.TransactionDate);
        var originalCreatedAt = created.CreatedAt;

        var fetched = await service.GetByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal(15000000.50m, fetched.Amount);

        var updated = await service.UpdateAsync(created.Id, new TransactionFormViewModel
        {
            Id = created.Id,
            Title = "Lương cập nhật",
            Amount = 16000000m,
            Type = TransactionType.Income,
            Category = "  ",
            TransactionDate = new DateTime(2026, 12, 6),
            Note = "Đã điều chỉnh"
        });

        Assert.True(updated);
        var afterUpdate = await service.GetByIdAsync(created.Id);
        Assert.NotNull(afterUpdate);
        Assert.Equal("Lương cập nhật", afterUpdate.Title);
        Assert.Equal(16000000m, afterUpdate.Amount);
        Assert.Null(afterUpdate.Category);
        Assert.Equal("Đã điều chỉnh", afterUpdate.Note);
        Assert.Equal(originalCreatedAt, afterUpdate.CreatedAt);

        Assert.True(await service.DeleteAsync(created.Id));
        Assert.Null(await service.GetByIdAsync(created.Id));
        Assert.False(await service.DeleteAsync(created.Id));
        Assert.False(await service.UpdateAsync(created.Id, new TransactionFormViewModel
        {
            Title = "Không tồn tại",
            Amount = 100m,
            Type = TransactionType.Expense,
            TransactionDate = DateTime.Today
        }));
    }

    [Fact]
    public async Task GetTransactionsAsync_ComputesExactIncomeExpenseAndBalance()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);

        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Lương",
            Amount = 1000.25m,
            Type = TransactionType.Income,
            Category = "Lương",
            TransactionDate = new DateTime(2026, 12, 1)
        });
        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Thưởng",
            Amount = 250.50m,
            Type = TransactionType.Income,
            Category = "Thưởng",
            TransactionDate = new DateTime(2026, 12, 2)
        });
        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Mua sắm",
            Amount = 1500.75m,
            Type = TransactionType.Expense,
            Category = "Mua sắm",
            TransactionDate = new DateTime(2026, 12, 3)
        });

        var result = await service.GetTransactionsAsync(new TransactionIndexViewModel());

        Assert.Equal(3, result.Transactions.Count);
        Assert.Equal(1250.75m, result.TotalIncome);
        Assert.Equal(1500.75m, result.TotalExpense);
        Assert.Equal(-250.00m, result.Balance);
    }

    [Fact]
    public async Task GetTransactionsAsync_EmptyDatabase_ReturnsZeroTotals()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);

        var result = await service.GetTransactionsAsync(new TransactionIndexViewModel());

        Assert.Empty(result.Transactions);
        Assert.Equal(0m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpense);
        Assert.Equal(0m, result.Balance);
        Assert.Empty(result.ExistingCategories);
    }

    [Fact]
    public async Task GetTransactionsAsync_FiltersByTypeCategoryAndDateRange()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);

        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Cà phê",
            Amount = 50000m,
            Type = TransactionType.Expense,
            Category = "Ăn uống",
            TransactionDate = new DateTime(2026, 12, 10)
        });
        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Tiền nhà",
            Amount = 3000000m,
            Type = TransactionType.Expense,
            Category = "Nhà cửa",
            TransactionDate = new DateTime(2026, 12, 15)
        });
        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Thưởng",
            Amount = 2000000m,
            Type = TransactionType.Income,
            Category = "Thưởng",
            TransactionDate = new DateTime(2026, 11, 20)
        });

        var byDate = await service.GetTransactionsAsync(new TransactionIndexViewModel
        {
            FromDate = new DateTime(2026, 12, 1),
            ToDate = new DateTime(2026, 12, 31)
        });
        Assert.Equal(2, byDate.Transactions.Count);
        Assert.Equal(0m, byDate.TotalIncome);
        Assert.Equal(3050000m, byDate.TotalExpense);
        Assert.Equal(-3050000m, byDate.Balance);

        var byTypeAndCategory = await service.GetTransactionsAsync(new TransactionIndexViewModel
        {
            Type = TransactionType.Expense,
            Category = "Ăn uống"
        });
        Assert.Single(byTypeAndCategory.Transactions);
        Assert.Equal(50000m, byTypeAndCategory.TotalExpense);

        var invalidRange = await service.GetTransactionsAsync(new TransactionIndexViewModel
        {
            FromDate = new DateTime(2026, 12, 31),
            ToDate = new DateTime(2026, 12, 1)
        });
        Assert.Empty(invalidRange.Transactions);
        Assert.Equal(0m, invalidRange.Balance);
    }

    [Fact]
    public async Task GetTransactionsAsync_KeywordSearch_HandlesVietnameseCaseInsensitively()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);

        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Ăn trưa văn phòng",
            Amount = 45000m,
            Type = TransactionType.Expense,
            Category = "Ăn uống",
            TransactionDate = new DateTime(2026, 12, 10)
        });
        await service.CreateAsync(new TransactionFormViewModel
        {
            Title = "Điện nước tháng 12",
            Amount = 500000m,
            Type = TransactionType.Expense,
            Category = "Hóa đơn",
            TransactionDate = new DateTime(2026, 12, 12)
        });

        var resultAn = await service.GetTransactionsAsync(new TransactionIndexViewModel { Keyword = "ăn trưa" });
        Assert.Single(resultAn.Transactions);
        Assert.Equal(45000m, resultAn.TotalExpense);

        var resultDien = await service.GetTransactionsAsync(new TransactionIndexViewModel { Keyword = "điện nước" });
        Assert.Single(resultDien.Transactions);
        Assert.Equal(500000m, resultDien.TotalExpense);
    }
}
