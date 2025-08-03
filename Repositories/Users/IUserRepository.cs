using System;
using NoldanRestAPi.Models;

namespace NoldanRestAPi.Repositories.Users;

public interface IUserRepository
{
    Task<User> InsertAsync(User user);
    Task<User> GetByIdAsync(Guid id);
    IQueryable<User> GetAll();
    Task<User> UpdateAsync(User user);
    Task<User> DeleteAsync(User user);
}
