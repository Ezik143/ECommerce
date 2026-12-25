using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Entity;
using ECommerce.Model.Enum;

namespace ECommerce.Services;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly UserMapper _userMapper;
    private readonly AddressMapper _addressMapper;

    public ProfileService(ApplicationDbContext context, UserMapper userMapper, AddressMapper addressMapper)
    {
        _context = context;
        _userMapper = userMapper;
        _addressMapper = addressMapper;
    }

    public async Task<User?> GetProfileAsync(int userId)
    {
        return await _context.User.FindAsync(userId);
    }

    public async Task<object> UpdateProfileDetailsAsync(int userId, CompleteProfileRequest request)
    {
        var user = await _context.User.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found");

        _userMapper.UpdateProfile(request, user);
        user.FullName = $"{request.FirstName} {request.MiddleName + " "}{request.LastName}".Trim();
        user.HasCompletedProfile = true;

        if (!string.IsNullOrEmpty(request.Street) ||
            !string.IsNullOrEmpty(request.City) ||
            !string.IsNullOrEmpty(request.State) ||
            !string.IsNullOrEmpty(request.PostalCode) ||
            !string.IsNullOrEmpty(request.Country))
        {
            var address = _addressMapper.ToEntity(request);
            address.UserId = user.UserId;
            address.IsDefault = true;
            _context.Add(address);
        }

        await _context.SaveChangesAsync();

        return new { message = "Profile completed successfully", user.HasCompletedProfile };
    }

    public async Task<object> SetUserRoleAsync(int userId, string role)
    {
        var user = await _context.User.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found");

        if (user.HasChosenRole)
            throw new InvalidOperationException("Role has already been chosen");

        if (!Enum.TryParse<UserRole>(role, true, out var parsedRole))
            throw new InvalidOperationException("Invalid role. Use 'Customer' or 'Seller'");

        if (parsedRole != UserRole.Customer && parsedRole != UserRole.Seller)
            throw new InvalidOperationException("Only Customer or Seller roles are allowed");

        user.Role = parsedRole;
        user.HasChosenRole = true;
        await _context.SaveChangesAsync();

        return new { user.Role, user.HasChosenRole };
    }
}
