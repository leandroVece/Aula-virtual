using Domain.Entities;
using Application.ingoing;
using Application.Outgoing;

namespace Application.UseCase;

public class UserPorfilUserCase : IUserPorfileUseCase
{
    private readonly IUserPorfileRepository _repository;
    public UserPorfilUserCase(IUserPorfileRepository repository)
    {
        _repository = repository;
    }
    public async Task<UserPorfile> CreateAsync(UserPorfile entity) => await _repository.CreateAsync(entity);
    public async Task<UserPorfile?> GetByIdAsync(Guid id) => await _repository.GetByIdAsync(id);
    public async Task<IEnumerable<UserPorfile>> GetAllAsync() => await _repository.GetAllAsync();
    public async Task<UserPorfile> UpdateAsync(UserPorfile entity) => await _repository.UpdateAsync(entity);
    public async Task<bool> DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}