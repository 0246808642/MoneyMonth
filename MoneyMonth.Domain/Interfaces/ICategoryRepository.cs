using MoneyMonth.Domain.Entities;

namespace MoneyMonth.Domain.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetByUserIdAsync(string userId);
    Task<Category?> GetByIdAsync(int id, string userId);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}
