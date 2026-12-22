using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public class TransactionService(AppDbContext dbContext) : ITransactionService
{
    public async Task<TransactionIndexViewModel> GetTransactionsAsync(
        TransactionIndexViewModel filter,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Transactions.AsNoTracking().AsQueryable();

        if (filter.Type.HasValue && Enum.IsDefined(filter.Type.Value))
        {
            query = query.Where(t => t.Type == filter.Type.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var category = filter.Category.Trim();
            query = query.Where(t => t.Category == category);
        }

        if (filter.FromDate.HasValue)
        {
            var fromDate = filter.FromDate.Value.Date;
            query = query.Where(t => t.TransactionDate >= fromDate);
        }

        if (filter.ToDate.HasValue)
        {
            var toDateExclusive = filter.ToDate.Value.Date.AddDays(1);
            query = query.Where(t => t.TransactionDate < toDateExclusive);
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

        // Apply keyword filtering in C# because SQLite LOWER() only folds ASCII characters.
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            transactions = transactions
                .Where(t =>
                    t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (t.Category != null && t.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Note != null && t.Note.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        var existingCategories = await GetExistingCategoriesAsync(cancellationToken);

        // Compute decimal totals in memory because SQLite stores decimal values as TEXT.
        filter.Transactions = transactions;
        filter.ExistingCategories = existingCategories;
        filter.TotalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);
        filter.TotalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        return filter;
    }

    public Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetExistingCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.Category != null && t.Category != string.Empty)
            .Select(t => t.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }

    public async Task<Transaction> CreateAsync(TransactionFormViewModel model, CancellationToken cancellationToken = default)
    {
        var transaction = new Transaction
        {
            Title = model.Title.Trim(),
            Amount = model.Amount!.Value,
            Type = model.Type!.Value,
            Category = NormalizeOptional(model.Category),
            TransactionDate = model.TransactionDate!.Value.Date,
            Note = NormalizeOptional(model.Note),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        return transaction;
    }

    public async Task<bool> UpdateAsync(int id, TransactionFormViewModel model, CancellationToken cancellationToken = default)
    {
        var transaction = await dbContext.Transactions.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (transaction is null)
        {
            return false;
        }

        transaction.Title = model.Title.Trim();
        transaction.Amount = model.Amount!.Value;
        transaction.Type = model.Type!.Value;
        transaction.Category = NormalizeOptional(model.Category);
        transaction.TransactionDate = model.TransactionDate!.Value.Date;
        transaction.Note = NormalizeOptional(model.Note);

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await dbContext.Transactions.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (transaction is null)
        {
            return false;
        }

        dbContext.Transactions.Remove(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
