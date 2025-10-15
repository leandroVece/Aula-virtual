using Domain.Entities;

namespace Application.Outgoing;

public interface IUserPorfileRepository
{
    Task<UserPorfile> CreateAsync(UserPorfile entity);
    Task<UserPorfile?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserPorfile>> GetAllAsync();
    Task<UserPorfile> UpdateAsync(UserPorfile entity);
    Task<bool> DeleteAsync(Guid id);
}