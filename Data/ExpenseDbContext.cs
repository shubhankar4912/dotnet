using Microsoft.EntityFrameworkCore;
using ExpenseClaimSystem.Models;

namespace ExpenseClaimSystem.Data
{
    public class ExpenseDbContext : DbContext
    {
        public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options) { }

        // This property represents the 'Expenses' table in the database
        public DbSet<Expense> Expenses { get; set; }
    }
}