using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync(int? year, int? month, CancellationToken cancellationToken = default);
}
