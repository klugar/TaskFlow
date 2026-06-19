using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Interfaces;

// This is a CONTRACT — it says "whoever implements me MUST have these methods"
// The Infrastructure layer will actually implement this
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(int id);
}