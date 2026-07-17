using ExpenseTracker.Domain.Base;
using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public ICollection<Category> Categories { get; private set; } = new List<Category>();
    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
    public ICollection<Budget> Budgets { get; private set; } = new List<Budget>();

    private User() { } // EF Core

    public User(string fullName, string email, string passwordHash)
        : base()
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
    }

    // Constructor for seeding with a specific ID
    public User(Guid id, string fullName, string email, string passwordHash)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
    }

    public void UpdateProfile(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        FullName = fullName;
        Email = email;
        UpdateTimestamp();
    }
}