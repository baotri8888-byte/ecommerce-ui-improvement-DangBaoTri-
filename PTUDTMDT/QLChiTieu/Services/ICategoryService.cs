using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryListItemViewModel>> GetCategoriesAsync(TransactionType? type = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetActiveCategoryNamesAsync(TransactionType type, CancellationToken cancellationToken = default);
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> GetTransactionCountAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage, Category? Category)> CreateAsync(CategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateAsync(int id, CategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, bool IsActive)> ToggleActiveAsync(int id, CancellationToken cancellationToken = default);
}
