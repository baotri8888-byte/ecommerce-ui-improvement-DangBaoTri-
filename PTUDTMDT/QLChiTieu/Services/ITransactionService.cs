using QLChiTieu.Models.Entities;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public interface ITransactionService
{
    Task<TransactionIndexViewModel> GetTransactionsAsync(TransactionIndexViewModel filter, CancellationToken cancellationToken = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetExistingCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Transaction> CreateAsync(TransactionFormViewModel model, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, TransactionFormViewModel model, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
