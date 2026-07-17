using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;

namespace ExpenseTracker.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public Task<IEnumerable<MonthlySummaryDto>> GetMonthlySummaryAsync(Guid userId, int year)
        => _reportRepository.GetMonthlySummaryAsync(userId, year);

    public Task<IEnumerable<BudgetUtilizationDto>> GetBudgetUtilizationAsync(Guid userId, int year, int month)
        => _reportRepository.GetBudgetUtilizationAsync(userId, year, month);

    public Task<IEnumerable<ExpensesByCategoryDto>> GetExpensesByCategoryAsync(Guid userId)
        => _reportRepository.GetExpensesByCategoryAsync(userId);

    public Task<IEnumerable<MonthlyExpensesDto>> GetMonthlyExpensesAsync(Guid userId, int year)
        => _reportRepository.GetMonthlyExpensesAsync(userId, year);

    public Task<IEnumerable<TopSpendingCategoryDto>> GetTopSpendingCategoriesAsync(Guid userId, int top)
        => _reportRepository.GetTopSpendingCategoriesAsync(userId, top);

    public Task<DashboardSummaryDto?> GetDashboardSummaryAsync(Guid userId)
        => _reportRepository.GetDashboardSummaryAsync(userId);

    public Task<IEnumerable<RecentExpenseDto>> GetRecentExpensesAsync(Guid userId, int count)
        => _reportRepository.GetRecentExpensesAsync(userId, count);
}