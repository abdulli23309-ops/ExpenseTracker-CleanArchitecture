using System.Data;
using Dapper;
using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<MonthlySummaryDto>> GetMonthlySummaryAsync(Guid userId, int year)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT
                YEAR(ExpenseDate) AS Year,
                MONTH(ExpenseDate) AS Month,
                SUM(Amount) AS TotalExpenses,
                COUNT(*) AS ExpenseCount
            FROM Expenses
            WHERE UserId = @UserId AND YEAR(ExpenseDate) = @Year AND IsDeleted = 0
            GROUP BY YEAR(ExpenseDate), MONTH(ExpenseDate)
            ORDER BY Month;";

        return await connection.QueryAsync<MonthlySummaryDto>(sql, new { UserId = userId, Year = year });
    }

    public async Task<IEnumerable<BudgetUtilizationDto>> GetBudgetUtilizationAsync(Guid userId, int year, int month)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT
                c.Name AS CategoryName,
                b.Amount AS BudgetAmount,
                ISNULL(SUM(e.Amount), 0) AS TotalExpenses,
                CASE WHEN b.Amount > 0 THEN ISNULL(SUM(e.Amount), 0) * 100.0 / b.Amount
                     ELSE 0 END AS UtilizationPercentage
            FROM Budgets b
            INNER JOIN Categories c ON b.CategoryId = c.Id
            LEFT JOIN Expenses e ON e.CategoryId = b.CategoryId
                AND YEAR(e.ExpenseDate) = @Year AND MONTH(e.ExpenseDate) = @Month AND e.IsDeleted = 0
            WHERE b.UserId = @UserId AND b.Year = @Year AND b.Month = @Month AND b.IsDeleted = 0
            GROUP BY c.Name, b.Amount;";

        return await connection.QueryAsync<BudgetUtilizationDto>(sql, new { UserId = userId, Year = year, Month = month });
    }

    public async Task<IEnumerable<ExpensesByCategoryDto>> GetExpensesByCategoryAsync(Guid userId)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT
                c.Name AS CategoryName,
                SUM(e.Amount) AS TotalAmount,
                COUNT(e.Id) AS ExpenseCount
            FROM Expenses e
            INNER JOIN Categories c ON e.CategoryId = c.Id
            WHERE e.UserId = @UserId AND e.IsDeleted = 0
            GROUP BY c.Name;";

        return await connection.QueryAsync<ExpensesByCategoryDto>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<MonthlyExpensesDto>> GetMonthlyExpensesAsync(Guid userId, int year)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT
                YEAR(ExpenseDate) AS Year,
                MONTH(ExpenseDate) AS Month,
                SUM(Amount) AS TotalAmount,
                COUNT(Id) AS ExpenseCount
            FROM Expenses
            WHERE UserId = @UserId AND YEAR(ExpenseDate) = @Year AND IsDeleted = 0
            GROUP BY YEAR(ExpenseDate), MONTH(ExpenseDate)
            ORDER BY Month;";

        return await connection.QueryAsync<MonthlyExpensesDto>(sql, new { UserId = userId, Year = year });
    }

    public async Task<IEnumerable<TopSpendingCategoryDto>> GetTopSpendingCategoriesAsync(Guid userId, int top = 5)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT TOP (@Top)
                c.Name AS CategoryName,
                SUM(e.Amount) AS TotalAmount,
                COUNT(e.Id) AS ExpenseCount
            FROM Expenses e
            INNER JOIN Categories c ON e.CategoryId = c.Id
            WHERE e.UserId = @UserId AND e.IsDeleted = 0
            GROUP BY c.Name
            ORDER BY SUM(e.Amount) DESC;";

        return await connection.QueryAsync<TopSpendingCategoryDto>(sql, new { UserId = userId, Top = top });
    }

    public async Task<DashboardSummaryDto?> GetDashboardSummaryAsync(Guid userId)
    {
        using var connection = CreateConnection();
        var now = DateTime.UtcNow;
        var sql = @"
            SELECT
                (SELECT ISNULL(SUM(Amount), 0) FROM Expenses
                 WHERE UserId = @UserId AND MONTH(ExpenseDate) = @Month AND YEAR(ExpenseDate) = @Year AND IsDeleted = 0) AS TotalExpensesCurrentMonth,
                (SELECT COUNT(*) FROM Expenses
                 WHERE UserId = @UserId AND MONTH(ExpenseDate) = @Month AND YEAR(ExpenseDate) = @Year AND IsDeleted = 0) AS ExpenseCountCurrentMonth,
                (SELECT ISNULL(SUM(Amount), 0) FROM Budgets
                 WHERE UserId = @UserId AND Month = @Month AND Year = @Year AND IsDeleted = 0) AS TotalBudgetCurrentMonth,
                (SELECT COUNT(*) FROM Categories
                 WHERE UserId = @UserId AND IsDeleted = 0) AS CategoryCount;";

        return await connection.QueryFirstOrDefaultAsync<DashboardSummaryDto>(sql,
            new { UserId = userId, Month = now.Month, Year = now.Year });
    }

    public async Task<IEnumerable<RecentExpenseDto>> GetRecentExpensesAsync(Guid userId, int count = 10)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT TOP (@Count)
                e.Id,
                e.Title,
                e.Amount,
                e.ExpenseDate,
                c.Name AS CategoryName
            FROM Expenses e
            INNER JOIN Categories c ON e.CategoryId = c.Id
            WHERE e.UserId = @UserId AND e.IsDeleted = 0
            ORDER BY e.ExpenseDate DESC;";

        return await connection.QueryAsync<RecentExpenseDto>(sql,
            new { UserId = userId, Count = count });
    }
}