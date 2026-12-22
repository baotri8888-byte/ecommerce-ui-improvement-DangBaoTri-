using QLChiTieu.Data;
using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;
using QLChiTieu.Services;
using QLChiTieu.Tests.Helpers;

namespace QLChiTieu.Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task SeedAsync_CreatesDefaultIncomeAndExpenseCategories_Idempotently()
    {
        using var db = new TestDatabase();

        await DbInitializer.SeedAsync(db.Context);
        await DbInitializer.SeedAsync(db.Context); // Idempotent second call

        var service = new CategoryService(db.Context);
        var income = await service.GetActiveCategoryNamesAsync(TransactionType.Income);
        var expense = await service.GetActiveCategoryNamesAsync(TransactionType.Expense);

        Assert.Equal(5, income.Count);
        Assert.Contains("Lương", income);
        Assert.Contains("Thưởng", income);
        Assert.Contains("Kinh doanh", income);
        Assert.Contains("Đầu tư", income);
        Assert.Contains("Khác", income);

        Assert.Equal(8, expense.Count);
        Assert.Contains("Ăn uống", expense);
        Assert.Contains("Đi lại", expense);
        Assert.Contains("Học tập", expense);
        Assert.Contains("Mua sắm", expense);
        Assert.Contains("Giải trí", expense);
        Assert.Contains("Hóa đơn", expense);
        Assert.Contains("Sức khỏe", expense);
        Assert.Contains("Khác", expense);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateInSameType_AllowsSameNameInDifferentType()
    {
        using var db = new TestDatabase();
        var service = new CategoryService(db.Context);

        var (ok1, _, _) = await service.CreateAsync(new CategoryFormViewModel
        {
            Name = "Khác",
            Type = TransactionType.Income,
            IsActive = true
        });
        var (okDup, errDup, _) = await service.CreateAsync(new CategoryFormViewModel
        {
            Name = "khác",
            Type = TransactionType.Income,
            IsActive = true
        });
        var (okOtherType, _, _) = await service.CreateAsync(new CategoryFormViewModel
        {
            Name = "Khác",
            Type = TransactionType.Expense,
            IsActive = true
        });

        Assert.True(ok1);
        Assert.False(okDup);
        Assert.NotNull(errDup);
        Assert.True(okOtherType);
    }

    [Fact]
    public async Task DeleteAsync_BlocksWhenUsedByTransaction_AllowsToggleActive()
    {
        using var db = new TestDatabase();
        var categoryService = new CategoryService(db.Context);

        var (_, _, created) = await categoryService.CreateAsync(new CategoryFormViewModel
        {
            Name = "Ăn uống",
            Type = TransactionType.Expense,
            IsActive = true
        });
        Assert.NotNull(created);

        db.Context.Transactions.Add(new Transaction
        {
            Title = "Bún bò",
            Amount = 45000m,
            Type = TransactionType.Expense,
            Category = "Ăn uống",
            TransactionDate = new DateTime(2026, 12, 22)
        });
        await db.Context.SaveChangesAsync();

        var (deleted, delError) = await categoryService.DeleteAsync(created.Id);
        Assert.False(deleted);
        Assert.Contains("đang được sử dụng", delError);

        var (toggled, isActive) = await categoryService.ToggleActiveAsync(created.Id);
        Assert.True(toggled);
        Assert.False(isActive);

        var activeExpense = await categoryService.GetActiveCategoryNamesAsync(TransactionType.Expense);
        Assert.DoesNotContain("Ăn uống", activeExpense);
    }
}
