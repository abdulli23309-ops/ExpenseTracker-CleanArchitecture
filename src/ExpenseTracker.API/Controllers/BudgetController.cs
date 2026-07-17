using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetController : ControllerBase
{
    private readonly IBudgetService _budgetService;
    private readonly ICurrentUserService _currentUserService;

    public BudgetController(IBudgetService budgetService, ICurrentUserService currentUserService)
    {
        _budgetService = budgetService;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BudgetDto>>> GetAll()
    {
        var userId = _currentUserService.UserId;
        var budgets = await _budgetService.GetUserBudgetsAsync(userId);
        return Ok(budgets);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BudgetDto>> GetById(Guid id)
    {
        var userId = _currentUserService.UserId;
        var budget = await _budgetService.GetByIdAsync(id, userId);
        if (budget is null)
            return NotFound();
        return Ok(budget);
    }

    [HttpPost]
    public async Task<ActionResult<BudgetDto>> Create(CreateBudgetDto dto)
    {
        var userId = _currentUserService.UserId;
        var budget = await _budgetService.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = budget.Id }, budget);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BudgetDto>> Update(Guid id, UpdateBudgetDto dto)
    {
        var userId = _currentUserService.UserId;
        var budget = await _budgetService.UpdateAsync(id, dto, userId);
        if (budget is null)
            return NotFound();
        return Ok(budget);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = _currentUserService.UserId;
        var result = await _budgetService.DeleteAsync(id, userId);
        if (!result)
            return NotFound();
        return NoContent();
    }
}