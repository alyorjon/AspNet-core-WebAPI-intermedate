using System;
using NoldanRestAPi.Data;
using NoldanRestAPi.Models;
using NoldanRestAPi.Repositories.Users;

namespace NoldanRestAPi.Services.Users;

public class UserService : IUserService
{

    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<User> AddAsync(User user)
    {
        return await _userRepository.InsertAsync(user);
    }


    public IQueryable<User> RetrieveAll()
    {
        return _userRepository.GetAll();
    }

    public async Task<User> RetrieveByIdAsync(Guid id)
    {
        User user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            throw new KeyNotFoundException($"User with ID {id} is not found.");
        }
        else
        {
            return user;
        }
    }
    public async Task<User> ModifyAsync(User user)
    {
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<User> RemoveByIdAsync(Guid id)
    {   
        User user=await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            return null;
        }
        return await _userRepository.DeleteAsync(user);
        
    }

}

