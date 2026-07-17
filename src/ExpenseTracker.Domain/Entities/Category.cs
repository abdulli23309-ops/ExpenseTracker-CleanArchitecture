using ExpenseTracker.Domain.Base;
using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.Domain.Entities;

public class Category : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public User User { get; private set; } = null!;
    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
    public ICollection<Budget> Budgets { get; private set; } = new List<Budget>();

    private Category() { }

    public Category(Guid userId, string name, string? description = null)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User ID is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");

        UserId = userId;
        Name = name;
        Description = description;
    }

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");

        Name = name;
        Description = description;
        UpdateTimestamp();
    }
}