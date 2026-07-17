using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService  ;
    private readonly ICurrentUserService _currentUserService;

    public ReportsController(IReportService reportService, ICurrentUserService currentUserService)
    {
        _reportService = reportService;
        _currentUserService = currentUserService;

    }

    [HttpGet("monthly-summary/{year}")]
    public async Task<IActionResult> GetMonthlySummary(int year)
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetMonthlySummaryAsync(userId, year);
        return Ok(data);
    }

    [HttpGet("budget-utilization/{year}/{month}")]
    public async Task<IActionResult> GetBudgetUtilization(int year, int month)
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetBudgetUtilizationAsync(userId, year, month);
        return Ok(data);
    }

    [HttpGet("expenses-by-category")]
    public async Task<IActionResult> GetExpensesByCategory()
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetExpensesByCategoryAsync(userId);
        return Ok(data);
    }

    [HttpGet("monthly-expenses/{year}")]
    public async Task<IActionResult> GetMonthlyExpenses(int year)
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetMonthlyExpensesAsync(userId, year);
        return Ok(data);
    }

    [HttpGet("top-spending-categories")]
    public async Task<IActionResult> GetTopSpendingCategories([FromQuery] int top = 5)
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetTopSpendingCategoriesAsync(userId, top);
        return Ok(data);
    }

    [HttpGet("dashboard-summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var userId = _currentUserService.UserId;
        var summary = await _reportService.GetDashboardSummaryAsync(userId);
        return Ok(summary);
    }

    [HttpGet("recent-expenses")]
    public async Task<IActionResult> GetRecentExpenses([FromQuery] int count = 10)
    {
        var userId = _currentUserService.UserId;
        var data = await _reportService.GetRecentExpensesAsync(userId, count);
        return Ok(data);
    }
}