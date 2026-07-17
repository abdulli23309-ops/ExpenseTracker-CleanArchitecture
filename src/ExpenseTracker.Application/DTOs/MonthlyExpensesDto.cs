namespace ExpenseTracker.Application.DTOs;

public class MonthlyExpensesDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalAmount { get; set; }
    public int ExpenseCount { get; set; }
}