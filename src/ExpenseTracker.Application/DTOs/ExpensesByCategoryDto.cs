namespace ExpenseTracker.Application.DTOs;

public class ExpensesByCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ExpenseCount { get; set; }
}