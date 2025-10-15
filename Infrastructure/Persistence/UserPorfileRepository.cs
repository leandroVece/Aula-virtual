using Domain.Entities;
using Application.Outgoing;
using Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class UserPorfileRepository : IUserPorfileRepository
{
    private readonly ApplicationDbContext _context;
    public UserPorfileRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<UserPorfile> CreateAsync(UserPorfile entity)
    {
        _context.UserPerfiles.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
    public async Task<UserPorfile?> GetByIdAsync(Guid id)
    {
        return await _context.UserPerfiles.FindAsync(id);
    }
    public async Task<IEnumerable<UserPorfile>> GetAllAsync()
    {
        return await _context.UserPerfiles.ToListAsync();
    }
    public async Task<UserPorfile> UpdateAsync(UserPorfile entity)
    {
        _context.UserPerfiles.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _context.UserPerfiles.FindAsync(id);
        if (entity == null) return false;
        _context.UserPerfiles.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}