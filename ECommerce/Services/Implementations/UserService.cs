using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserMapper _userMapper;

    public UserService(ApplicationDbContext context, UserMapper userMapper)
    {
        _context = context;
        _userMapper = userMapper;
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var entities = await _context.User.ToListAsync();
        return entities.Select(_userMapper.ToDto).ToList();
    }

    public async Task<UserResponse?> GetUserByIdAsync(int id)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity == null)
            return null;
        return _userMapper.ToDto(entity);
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var entity = _userMapper.ToEntity(request);
        entity.CreatedAt = DateTime.UtcNow;
        _context.User.Add(entity);
        await _context.SaveChangesAsync();
        return _userMapper.ToDto(entity);
    }

    public async Task<UserResponse?> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity == null)
            return null;

        _userMapper.UpdateEntity(request, entity);
        await _context.SaveChangesAsync();
        return _userMapper.ToDto(entity);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity == null)
            return false;

        _context.User.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}