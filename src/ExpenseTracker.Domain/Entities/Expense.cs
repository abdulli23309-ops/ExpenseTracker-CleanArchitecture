using ExpenseTracker.Domain.Base;
using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.Domain.Entities;

public class Expense : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime ExpenseDate { get; private set; }

    public User User { get; private set; } = null!;
    public Category Category { get; private set; } = null!;

    private Expense() { }

    public Expense(Guid userId, Guid categoryId, string title, decimal amount, DateTime expenseDate, string? description = null)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User ID is required.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Category ID is required.");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Expense title is required.");
        if (amount <= 0)
            throw new DomainException("Expense amount must be greater than zero.");

        UserId = userId;
        CategoryId = categoryId;
        Title = title;
        Amount = amount;
        ExpenseDate = expenseDate;
        Description = description;
    }

    public void UpdateDetails(string title, decimal amount, DateTime expenseDate, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Expense title is required.");
        if (amount <= 0)
            throw new DomainException("Expense amount must be greater than zero.");

        Title = title;
        Amount = amount;
        ExpenseDate = expenseDate;
        Description = description;
        UpdateTimestamp();
    }
}