using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using QLChiTieu.Controllers;
using QLChiTieu.Models.Enums;
using QLChiTieu.Models.ViewModels;
using QLChiTieu.Services;
using QLChiTieu.Tests.Helpers;

namespace QLChiTieu.Tests;

public class ValidationAndControllerTests
{
    private static List<ValidationResult> Validate(TransactionFormViewModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void TransactionFormViewModel_ValidModel_PassesValidation()
    {
        var model = new TransactionFormViewModel
        {
            Title = "Mua sách",
            Amount = 0.01m,
            Type = TransactionType.Expense,
            Category = "Học tập",
            TransactionDate = new DateTime(2026, 12, 22),
            Note = "Sách ASP.NET Core"
        };

        Assert.Empty(Validate(model));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TransactionFormViewModel_MissingTitle_FailsValidation(string title)
    {
        var model = new TransactionFormViewModel
        {
            Title = title,
            Amount = 100m,
            Type = TransactionType.Expense,
            TransactionDate = DateTime.Today
        };

        var errors = Validate(model);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(TransactionFormViewModel.Title)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.0)]
    [InlineData(-50.0)]
    [InlineData(0.001)]
    public void TransactionFormViewModel_InvalidAmount_FailsValidation(double? amount)
    {
        var model = new TransactionFormViewModel
        {
            Title = "Test",
            Amount = amount.HasValue ? (decimal)amount.Value : null,
            Type = TransactionType.Income,
            TransactionDate = DateTime.Today
        };

        var errors = Validate(model);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(TransactionFormViewModel.Amount)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(99)]
    public void TransactionFormViewModel_InvalidType_FailsValidation(int? type)
    {
        var model = new TransactionFormViewModel
        {
            Title = "Test",
            Amount = 100m,
            Type = type.HasValue ? (TransactionType)type.Value : null,
            TransactionDate = DateTime.Today
        };

        var errors = Validate(model);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(TransactionFormViewModel.Type)));
    }

    [Fact]
    public void TransactionFormViewModel_MissingDate_FailsValidation()
    {
        var model = new TransactionFormViewModel
        {
            Title = "Test",
            Amount = 100m,
            Type = TransactionType.Expense,
            TransactionDate = null
        };

        var errors = Validate(model);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(TransactionFormViewModel.TransactionDate)));
    }

    [Fact]
    public async Task TransactionsController_CreateInvalid_ReturnsViewWithoutSavingAndNoDuplicateErrors()
    {
        using var db = new TestDatabase();
        var service = new TransactionService(db.Context);
        var controller = new TransactionsController(service, new CategoryService(db.Context));

        var invalidModel = new TransactionFormViewModel
        {
            Title = "",
            Amount = -10m,
            Type = (TransactionType)99,
            TransactionDate = null
        };
        controller.ModelState.AddModelError(nameof(invalidModel.Title), "Required");

        var result = await controller.Create(invalidModel, CancellationToken.None);

        Assert.IsType<ViewResult>(result);
        Assert.Empty(db.Context.Transactions);
        Assert.Single(controller.ModelState[nameof(invalidModel.Title)]!.Errors);
        Assert.Single(controller.ModelState[nameof(invalidModel.Amount)]!.Errors);
        Assert.Single(controller.ModelState[nameof(invalidModel.Type)]!.Errors);
        Assert.Single(controller.ModelState[nameof(invalidModel.TransactionDate)]!.Errors);
    }

    [Fact]
    public async Task TransactionsController_EditMismatchedId_ReturnsBadRequest()
    {
        using var db = new TestDatabase();
        var controller = new TransactionsController(new TransactionService(db.Context), new CategoryService(db.Context));

        var result = await controller.Edit(1, new TransactionFormViewModel { Id = 2 }, CancellationToken.None);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task TransactionsController_DeleteMissing_SetsErrorTempDataAndRedirects()
    {
        using var db = new TestDatabase();
        var controller = new TransactionsController(new TransactionService(db.Context), new CategoryService(db.Context))
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new NoOpTempDataProvider())
        };

        var result = await controller.DeleteConfirmed(999, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TransactionsController.Index), redirect.ActionName);
        Assert.NotNull(controller.TempData["Error"]);
    }

    private sealed class NoOpTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
