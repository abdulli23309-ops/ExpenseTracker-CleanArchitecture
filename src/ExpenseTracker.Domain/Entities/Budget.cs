using ExpenseTracker.Domain.Base;
using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.Domain.Entities;

public class Budget : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }

    public User User { get; private set; } = null!;
    public Category Category { get; private set; } = null!;

    private Budget() { }

    public Budget(Guid userId, Guid categoryId, decimal amount, int month, int year)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User ID is required.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Category ID is required.");
        if (amount <= 0)
            throw new DomainException("Budget amount must be greater than zero.");
        if (month < 1 || month > 12)
            throw new DomainException("Month must be between 1 and 12.");
        // Year validation: only ensure a sensible minimum (no magic ceiling)
        if (year < 2000)
            throw new DomainException("Year must not be earlier than 2000.");

        UserId = userId;
        CategoryId = categoryId;
        Amount = amount;
        Month = month;
        Year = year;
    }

    public void UpdateAmount(decimal newAmount)
    {
        if (newAmount <= 0)
            throw new DomainException("Budget amount must be greater than zero.");
        Amount = newAmount;
        UpdateTimestamp();
    }
}