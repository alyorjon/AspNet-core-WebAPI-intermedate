using System;
using Microsoft.EntityFrameworkCore;
using NoldanRestAPi.Data;
using NoldanRestAPi.Models;

namespace NoldanRestAPi.Repositories.Users;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<User> InsertAsync(User user)
    {
        await _context.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public IQueryable<User> GetAll()
    {
        return _context.Users;
    }

    public async Task<User> GetByIdAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> UpdateAsync(User user)
    {
        _context.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }
    public async Task<User> DeleteAsync(User user)
    {
        _context.Remove(user);
        await _context.SaveChangesAsync();
        return user; // Assuming you want to return null after deletion, adjust as needed.
    }

}
