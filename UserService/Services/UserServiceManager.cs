using UserService.Models;
using UserService.Repositories;

namespace UserService.Services;

public class UserServiceManager : IUserService
{
    private readonly IUserRepository _repository;

    public UserServiceManager(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddUserAsync(User user)
    {
        await _repository.AddAsync(user);
    }

    public async Task UpdateUserAsync(User user)
    {
        await _repository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}