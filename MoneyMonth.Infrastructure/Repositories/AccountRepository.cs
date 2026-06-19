using Microsoft.EntityFrameworkCore;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Interfaces;
using MoneyMonth.Infrastructure.Data;

namespace MoneyMonth.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Account>> GetByUserIdAsync(string userId)
    {
        return await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
    }

    public async Task<Account?> GetByIdAsync(int id, string userId)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
    }

    public async Task AddAsync(Account account)
    {
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account != null)
        {
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }
    }
}
