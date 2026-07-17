namespace ExpenseTracker.Application.DTOs;

public class BudgetUtilizationDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal UtilizationPercentage { get; set; }
}