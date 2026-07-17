namespace ExpenseTracker.Application.DTOs;

public class MonthlySummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalExpenses { get; set; }
    public int ExpenseCount { get; set; }
}