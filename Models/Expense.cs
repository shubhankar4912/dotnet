namespace ExpenseClaimSystem.Models
{
    public class Expense
    {
        public int Id { get; set; } // EF Core automatically makes this the Primary Key
        public string EmployeeName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;
    }
}