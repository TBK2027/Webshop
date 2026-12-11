using GamerGear.Domain.Entities;
using GamerGear.Domain.Enums;
using GamerGear.Domain.Exceptions;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
namespace GamerGear.Infrastructure.Repositories;
public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<List<User>> GetAllAsync() => context.Users.AsNoTracking().OrderBy(e => e.Id).ToListAsync();
    public Task<User?> GetByIdAsync(int id) => context.Users.FirstOrDefaultAsync(e => e.Id == id);
    public Task<User?> GetByUsernameAsync(string username) => context.Users.FirstOrDefaultAsync(e => e.Username == username);
    public Task<User?> GetByEmailAsync(string email) => context.Users.FirstOrDefaultAsync(e => e.Email == email);
    public Task<int> CountAdminsAsync() => context.Users.CountAsync(e => e.Role == UserRole.ADMIN);
    public async Task AddAsync(User entity)
    {
        context.Users.Add(entity);
        await SaveAsync();
    }
    public async Task UpdateAsync(User entity)
    {
        context.Users.Update(entity);
        await SaveAsync();
    }
    public async Task DeleteAsync(User entity)
    {
        context.Users.Remove(entity);
        await SaveAsync();
    }
    private async Task SaveAsync()
    {
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw new ConflictException("Az adat időközben megváltozott vagy törlődött."); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        { throw new ConflictException("Az egyedi érték már foglalt."); }
    }
}
