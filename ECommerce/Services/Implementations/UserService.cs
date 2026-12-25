using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var entities = await _context.User.ToListAsync();
        return entities.Select(ToResponse).ToList();
    }

    public async Task<UserResponse?> GetUserByIdAsync(int id)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity == null)
            return null;
        return ToResponse(entity);
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var entity = new User
        {
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };
        _context.User.Add(entity);
        await _context.SaveChangesAsync();
        return ToResponse(entity);
    }

    public async Task<UserResponse?> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity == null)
            return null;

        entity.UserId = request.UserId;
        entity.Email = request.Email;
        entity.FullName = request.FullName;
        entity.Role = request.Role;
        await _context.SaveChangesAsync();
        return ToResponse(entity);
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

    private static UserResponse ToResponse(User user) => new()
    {
        UserId = user.UserId,
        Email = user.Email,
        FullName = user.FullName,
        Role = user.Role,
        CreatedAt = user.CreatedAt
    };
}