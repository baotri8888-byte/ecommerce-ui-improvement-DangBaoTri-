using Microsoft.AspNetCore.Mvc;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;
using QLChiTieu.Services;

namespace QLChiTieu.Controllers;

public class CategoriesController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(TransactionType? type, CancellationToken cancellationToken)
    {
        ViewBag.SelectedType = type;
        var categories = await categoryService.GetCategoriesAsync(type, cancellationToken);
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (model.Type is null || !Enum.IsDefined(model.Type.Value))
        {
            ModelState.AddModelError(nameof(model.Type), "Loại danh mục không hợp lệ.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, errorMessage, _) = await categoryService.CreateAsync(model, cancellationToken);
        if (!success)
        {
            ModelState.AddModelError(nameof(model.Name), errorMessage ?? "Không thể tạo danh mục.");
            return View(model);
        }

        TempData["Success"] = "Đã thêm danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var category = await categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        var model = new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            Description = category.Description,
            IsActive = category.IsActive,
            IsDefault = category.IsDefault
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (model.Type is null || !Enum.IsDefined(model.Type.Value))
        {
            ModelState.AddModelError(nameof(model.Type), "Loại danh mục không hợp lệ.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, errorMessage) = await categoryService.UpdateAsync(id, model, cancellationToken);
        if (!success)
        {
            if (errorMessage == "Không tìm thấy danh mục.")
            {
                return NotFound();
            }

            ModelState.AddModelError(nameof(model.Name), errorMessage ?? "Không thể cập nhật danh mục.");
            return View(model);
        }

        TempData["Success"] = "Đã cập nhật danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewBag.TransactionCount = await categoryService.GetTransactionCountAsync(id, cancellationToken);
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var (success, errorMessage) = await categoryService.DeleteAsync(id, cancellationToken);
        if (!success)
        {
            TempData["Error"] = errorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Đã xóa danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, CancellationToken cancellationToken)
    {
        var (success, isActive) = await categoryService.ToggleActiveAsync(id, cancellationToken);
        if (!success)
        {
            TempData["Error"] = "Không tìm thấy danh mục.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = isActive ? "Đã kích hoạt lại danh mục." : "Đã ngừng hoạt động danh mục.";
        return RedirectToAction(nameof(Index));
    }
}
