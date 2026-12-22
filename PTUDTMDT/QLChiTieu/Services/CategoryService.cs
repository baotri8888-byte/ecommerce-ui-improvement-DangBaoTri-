using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public class CategoryService(AppDbContext dbContext) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryListItemViewModel>> GetCategoriesAsync(
        TransactionType? type = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Categories.AsNoTracking().AsQueryable();

        if (type.HasValue && Enum.IsDefined(type.Value))
        {
            query = query.Where(c => c.Type == type.Value);
        }

        var categories = await query
            .OrderBy(c => c.Type)
            .ThenByDescending(c => c.IsActive)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var transactions = await dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.Category != null && t.Category != string.Empty)
            .Select(t => new { t.Type, Category = t.Category! })
            .ToListAsync(cancellationToken);

        var countLookup = transactions
            .GroupBy(t => $"{t.Type}:{t.Category.Trim().ToLowerInvariant()}")
            .ToDictionary(g => g.Key, g => g.Count());

        return categories
            .Select(c =>
            {
                var key = $"{c.Type}:{c.Name.Trim().ToLowerInvariant()}";
                return new CategoryListItemViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = c.Type,
                    Description = c.Description,
                    IsDefault = c.IsDefault,
                    IsActive = c.IsActive,
                    TransactionCount = countLookup.GetValueOrDefault(key, 0)
                };
            })
            .ToList();
    }

    public async Task<IReadOnlyList<string>> GetActiveCategoryNamesAsync(
        TransactionType type,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.Type == type)
            .OrderBy(c => c.Name)
            .Select(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<int> GetTransactionCountAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);

        if (category is null)
        {
            return 0;
        }

        var targetName = category.Name.Trim();
        var sameTypeCategories = await dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.Type == category.Type && t.Category != null)
            .Select(t => t.Category!)
            .ToListAsync(cancellationToken);

        return sameTypeCategories.Count(c => string.Equals(c.Trim(), targetName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<(bool Success, string? ErrorMessage, Category? Category)> CreateAsync(
        CategoryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var name = model.Name.Trim();
        var type = model.Type!.Value;

        if (await ExistsDuplicateAsync(name, type, excludeId: null, cancellationToken))
        {
            return (false, $"Danh mục \"{name}\" cho loại này đã tồn tại.", null);
        }

        var category = new Category
        {
            Name = name,
            Type = type,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            IsDefault = false,
            IsActive = model.IsActive
        };

        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);

        return (true, null, category);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(
        int id,
        CategoryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (category is null)
        {
            return (false, "Không tìm thấy danh mục.");
        }

        var name = model.Name.Trim();
        var type = model.Type!.Value;

        if (await ExistsDuplicateAsync(name, type, excludeId: id, cancellationToken))
        {
            return (false, $"Danh mục \"{name}\" cho loại này đã tồn tại.");
        }

        var oldName = category.Name;
        var oldType = category.Type;

        category.Name = name;
        category.Type = type;
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        category.IsActive = model.IsActive;

        // Keep existing transactions in sync if the category name was renamed under the same type.
        if (oldType == type && !string.Equals(oldName, name, StringComparison.Ordinal))
        {
            var relatedTransactions = await dbContext.Transactions
                .Where(t => t.Type == oldType && t.Category != null)
                .ToListAsync(cancellationToken);

            foreach (var tx in relatedTransactions.Where(t => string.Equals(t.Category!.Trim(), oldName.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                tx.Category = name;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (category is null)
        {
            return (false, "Không tìm thấy danh mục cần xóa.");
        }

        var usedCount = await GetTransactionCountAsync(id, cancellationToken);
        if (usedCount > 0)
        {
            return (false, $"Không thể xóa danh mục \"{category.Name}\" vì đang được sử dụng bởi {usedCount} giao dịch. Bạn có thể chọn Ngừng hoạt động.");
        }

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, bool IsActive)> ToggleActiveAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (category is null)
        {
            return (false, false);
        }

        category.IsActive = !category.IsActive;
        await dbContext.SaveChangesAsync(cancellationToken);
        return (true, category.IsActive);
    }

    private async Task<bool> ExistsDuplicateAsync(
        string name,
        TransactionType type,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        var existingNames = await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.Type == type && (!excludeId.HasValue || c.Id != excludeId.Value))
            .Select(c => c.Name)
            .ToListAsync(cancellationToken);

        return existingNames.Any(n => string.Equals(n.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
