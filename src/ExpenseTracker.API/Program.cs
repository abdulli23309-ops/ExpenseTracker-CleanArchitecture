using ExpenseTracker.API.Extensions;
using ExpenseTracker.API.Middleware;
using ExpenseTracker.Application;
using ExpenseTracker.Infrastructure;
using ExpenseTracker.Infrastructure.Data;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ── Service Registrations ──────────────────────────

builder.Services.AddControllers();
builder.Services.AddApplication();                          // Application services + current user
builder.Services.AddInfrastructure(builder.Configuration); // DbContext + repositories

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining(typeof(ExpenseTracker.Application.Validators.CreateCategoryDtoValidator));
builder.Services.AddFluentValidationAutoValidation();

// Swagger
builder.Services.AddSwaggerDocumentation();

// ProblemDetails for standardized errors
builder.Services.AddProblemDetails();

// Health Checks
builder.Services.AddHealthChecks();

// CORS (open only for development)
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
}

var app = builder.Build();

// ── Middleware Pipeline ─────────────────────────────

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// ── Database Seeding (Development only) ─────────────
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DatabaseSeeder.SeedAsync(context);
}

app.Run();