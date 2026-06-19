using MoneyMonth.Domain.Entities;

namespace MoneyMonth.Domain.Interfaces;

public interface IAccountRepository
{
    Task<IEnumerable<Account>> GetByUserIdAsync(string userId);
    Task<Account?> GetByIdAsync(int id, string userId);
    Task AddAsync(Account account);
    Task UpdateAsync(Account account);
    Task DeleteAsync(int id);
}
