using MoneyMonth.Domain.Entities;

namespace MoneyMonth.Application.DTOs;

public class DashboardDto
{
    public decimal TotalBalance { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public List<Transaction> RecentTransactions { get; set; } = new();
    public List<CategoryExpenseDto> ExpensesByCategory { get; set; } = new();
}

public class CategoryExpenseDto
{
    public string CategoryName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
