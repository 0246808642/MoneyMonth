using MoneyMonth.Application.DTOs;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Enums;
using MoneyMonth.Domain.Interfaces;

namespace MoneyMonth.Application.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardDataAsync(string userId, DateTime startDate, DateTime endDate);
}

public class DashboardService : IDashboardService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public DashboardService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<DashboardDto> GetDashboardDataAsync(string userId, DateTime startDate, DateTime endDate)
    {
        var accounts = await _accountRepository.GetByUserIdAsync(userId);
        var totalBalance = accounts.Sum(a => a.Balance);

        var transactions = await _transactionRepository.GetTransactionsByDateRangeAsync(userId, startDate, endDate);

        var totalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var totalExpenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        var expensesByCategory = transactions
            .Where(t => t.Type == TransactionType.Expense && t.Category != null)
            .GroupBy(t => t.Category)
            .Select(g => new CategoryExpenseDto
            {
                CategoryName = g.Key!.Name,
                Color = g.Key.Color,
                Amount = g.Sum(t => t.Amount)
            })
            .OrderByDescending(x => x.Amount)
            .ToList();

        var recentTransactions = transactions.Take(5).ToList();

        return new DashboardDto
        {
            TotalBalance = totalBalance,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            RecentTransactions = recentTransactions,
            ExpensesByCategory = expensesByCategory
        };
    }
}
