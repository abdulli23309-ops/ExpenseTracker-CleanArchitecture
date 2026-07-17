using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IReportRepository
{
    Task<IEnumerable<MonthlySummaryDto>> GetMonthlySummaryAsync(Guid userId, int year);
    Task<IEnumerable<BudgetUtilizationDto>> GetBudgetUtilizationAsync(Guid userId, int year, int month);
    Task<IEnumerable<ExpensesByCategoryDto>> GetExpensesByCategoryAsync(Guid userId);
    Task<IEnumerable<MonthlyExpensesDto>> GetMonthlyExpensesAsync(Guid userId, int year);
    Task<IEnumerable<TopSpendingCategoryDto>> GetTopSpendingCategoriesAsync(Guid userId, int top = 5);

    // New reports
    Task<DashboardSummaryDto?> GetDashboardSummaryAsync(Guid userId);
    Task<IEnumerable<RecentExpenseDto>> GetRecentExpensesAsync(Guid userId, int count = 10);
}