using Microsoft.EntityFrameworkCore;
using QLChiTieu.Models.Entities;
using QLChiTieu.Models.Enums;

namespace QLChiTieu.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var defaultCategories = new List<Category>
        {
            // Thu nhập
            new() { Name = "Lương", Type = TransactionType.Income, Description = "Thu nhập từ lương chính thức", IsDefault = true, IsActive = true },
            new() { Name = "Thưởng", Type = TransactionType.Income, Description = "Tiền thưởng, hoa hồng", IsDefault = true, IsActive = true },
            new() { Name = "Kinh doanh", Type = TransactionType.Income, Description = "Doanh thu, lợi nhuận kinh doanh", IsDefault = true, IsActive = true },
            new() { Name = "Đầu tư", Type = TransactionType.Income, Description = "Lãi tiết kiệm, cổ tức, đầu tư", IsDefault = true, IsActive = true },
            new() { Name = "Khác", Type = TransactionType.Income, Description = "Các khoản thu nhập khác", IsDefault = true, IsActive = true },

            // Chi tiêu
            new() { Name = "Ăn uống", Type = TransactionType.Expense, Description = "Chi phí ăn uống hàng ngày", IsDefault = true, IsActive = true },
            new() { Name = "Đi lại", Type = TransactionType.Expense, Description = "Xăng xe, gửi xe, di chuyển", IsDefault = true, IsActive = true },
            new() { Name = "Học tập", Type = TransactionType.Expense, Description = "Sách vở, khóa học, học phí", IsDefault = true, IsActive = true },
            new() { Name = "Mua sắm", Type = TransactionType.Expense, Description = "Quần áo, đồ dùng cá nhân", IsDefault = true, IsActive = true },
            new() { Name = "Giải trí", Type = TransactionType.Expense, Description = "Xem phim, du lịch, giải trí", IsDefault = true, IsActive = true },
            new() { Name = "Hóa đơn", Type = TransactionType.Expense, Description = "Điện, nước, internet, thuê nhà", IsDefault = true, IsActive = true },
            new() { Name = "Sức khỏe", Type = TransactionType.Expense, Description = "Khám bệnh, thuốc men, thể thao", IsDefault = true, IsActive = true },
            new() { Name = "Khác", Type = TransactionType.Expense, Description = "Các khoản chi tiêu khác", IsDefault = true, IsActive = true }
        };

        var existingKeys = await dbContext.Categories
            .AsNoTracking()
            .Select(c => new { c.Name, c.Type })
            .ToListAsync(cancellationToken);

        var existingSet = existingKeys
            .Select(k => $"{k.Type}:{k.Name.Trim().ToLowerInvariant()}")
            .ToHashSet();

        var toAdd = defaultCategories
            .Where(c => !existingSet.Contains($"{c.Type}:{c.Name.Trim().ToLowerInvariant()}"))
            .ToList();

        if (toAdd.Count > 0)
        {
            dbContext.Categories.AddRange(toAdd);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
