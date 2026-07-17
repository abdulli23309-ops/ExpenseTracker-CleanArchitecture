namespace ExpenseTracker.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
}