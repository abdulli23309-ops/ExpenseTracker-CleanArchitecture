namespace ExpenseTracker.Application.DTOs;

public class DashboardSummaryDto
{
    public decimal TotalExpensesCurrentMonth { get; set; }
    public int ExpenseCountCurrentMonth { get; set; }
    public decimal TotalBudgetCurrentMonth { get; set; }
    public int CategoryCount { get; set; }
}