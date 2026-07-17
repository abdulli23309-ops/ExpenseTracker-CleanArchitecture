using ExpenseTracker.Application.Interfaces;

namespace ExpenseTracker.Application.Services;

public class CurrentUserService : ICurrentUserService
{
    // Temporary – will be replaced by JWT claims in Phase 6
    public Guid UserId => Guid.Parse("11111111-1111-1111-1111-111111111111");
}