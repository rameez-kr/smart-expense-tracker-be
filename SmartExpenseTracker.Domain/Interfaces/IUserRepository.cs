using SmartExpenseTracker.Domain.Entities;

namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface IUserRepository:IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> SearchUserAsync(string? searchQuery, int page, int pageSize);
        Task<int> GetSearchCountAsync(string? searchQuery);
    }
}
