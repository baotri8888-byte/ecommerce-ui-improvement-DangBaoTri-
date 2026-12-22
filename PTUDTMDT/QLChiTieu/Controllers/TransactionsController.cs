using Microsoft.AspNetCore.Mvc;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;
using QLChiTieu.Services;

namespace QLChiTieu.Controllers;

public class TransactionsController(
    ITransactionService transactionService,
    ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(TransactionIndexViewModel filter, CancellationToken cancellationToken)
    {
        var viewModel = await transactionService.GetTransactionsAsync(filter, cancellationToken);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var viewModel = new TransactionFormViewModel
        {
            TransactionDate = DateTime.Today
        };
        await PopulateCategoryOptionsAsync(viewModel, cancellationToken);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model, CancellationToken cancellationToken)
    {
        ValidateBusinessRules(model);

        if (!ModelState.IsValid)
        {
            await PopulateCategoryOptionsAsync(model, cancellationToken);
            return View(model);
        }

        await transactionService.CreateAsync(model, cancellationToken);
        TempData["Success"] = "Đã thêm giao dịch thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var transaction = await transactionService.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return NotFound();
        }

        var viewModel = new TransactionFormViewModel
        {
            Id = transaction.Id,
            Title = transaction.Title,
            Amount = transaction.Amount,
            Type = transaction.Type,
            Category = transaction.Category,
            TransactionDate = transaction.TransactionDate,
            Note = transaction.Note
        };
        await PopulateCategoryOptionsAsync(viewModel, cancellationToken);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TransactionFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ValidateBusinessRules(model);

        if (!ModelState.IsValid)
        {
            await PopulateCategoryOptionsAsync(model, cancellationToken);
            return View(model);
        }

        var updated = await transactionService.UpdateAsync(id, model, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Đã cập nhật giao dịch thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var transaction = await transactionService.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var deleted = await transactionService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            TempData["Error"] = "Không tìm thấy giao dịch cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Đã xóa giao dịch thành công.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateBusinessRules(TransactionFormViewModel model)
    {
        if (!HasError(nameof(model.Title)) && string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(nameof(model.Title), "Vui lòng nhập tiêu đề giao dịch.");
        }

        if (!HasError(nameof(model.Amount)) && (model.Amount is null || model.Amount <= 0))
        {
            ModelState.AddModelError(nameof(model.Amount), "Số tiền phải lớn hơn 0.");
        }

        if (!HasError(nameof(model.Type)) && (model.Type is null || !Enum.IsDefined(model.Type.Value)))
        {
            ModelState.AddModelError(nameof(model.Type), "Loại giao dịch không hợp lệ.");
        }

        if (!HasError(nameof(model.TransactionDate)) && model.TransactionDate is null)
        {
            ModelState.AddModelError(nameof(model.TransactionDate), "Vui lòng chọn ngày giao dịch.");
        }
    }

    private async Task PopulateCategoryOptionsAsync(TransactionFormViewModel model, CancellationToken cancellationToken)
    {
        model.IncomeCategories = await categoryService.GetActiveCategoryNamesAsync(TransactionType.Income, cancellationToken);
        model.ExpenseCategories = await categoryService.GetActiveCategoryNamesAsync(TransactionType.Expense, cancellationToken);
        model.ExistingCategories = model.IncomeCategories.Concat(model.ExpenseCategories).Distinct().ToList();
    }

    private bool HasError(string fieldName)
    {
        return ModelState.TryGetValue(fieldName, out var entry) && entry.Errors.Count > 0;
    }
}
