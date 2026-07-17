namespace ExpenseTracker.Application.DTOs;

public class TopSpendingCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ExpenseCount { get; set; }
}