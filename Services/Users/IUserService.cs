using System;
using NoldanRestAPi.Models;

namespace NoldanRestAPi.Services.Users;

public interface IUserService
{
    Task<User> AddAsync(User user);
    Task<User> RetrieveByIdAsync(Guid id);
    IQueryable<User> RetrieveAll();
    Task<User> ModifyAsync(User user);
    Task<User> RemoveByIdAsync(Guid id);
}
