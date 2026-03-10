using ExpenseClaimSystem.Data;
using ExpenseClaimSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Register the Database Context
builder.Services.AddDbContext<ExpenseDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// --------------------------------------------------------
// MINIMAL API ENDPOINTS
// --------------------------------------------------------

// GET: Fetch all expenses from the database
app.MapGet("/api/expense", async (ExpenseDbContext db) =>
{
    var expenses = await db.Expenses.ToListAsync();
    return Results.Ok(expenses);
});

// POST: Add a new expense to the database
app.MapPost("/api/expense", async (Expense expense, ExpenseDbContext db) =>
{
    db.Expenses.Add(expense);
    await db.SaveChangesAsync(); // This commits the INSERT statement to SQL Server
    
    return Results.Created($"/api/expense/{expense.Id}", expense);
});

app.Run();