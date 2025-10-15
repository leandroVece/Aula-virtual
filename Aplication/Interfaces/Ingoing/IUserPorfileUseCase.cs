using Domain.Entities;

namespace Application.ingoing;

public interface IUserPorfileUseCase
{
    Task<UserPorfile> CreateAsync(UserPorfile entity);
    Task<UserPorfile?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserPorfile>> GetAllAsync();
    Task<UserPorfile> UpdateAsync(UserPorfile entity);
    Task<bool> DeleteAsync(Guid id);
}