using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Entity;
using ECommerce.Model.Enum;

namespace ECommerce.Services;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _context;

    public ProfileService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetProfileAsync(int userId)
    {
        return await _context.User.FindAsync(userId);
    }

    public async Task<object> UpdateProfileDetailsAsync(int userId, CompleteProfileRequest request)
    {
        var user = await _context.User.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found");

        user.FirstName = request.FirstName;
        user.MiddleName = request.MiddleName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.FullName = $"{request.FirstName} {request.MiddleName + " "}{request.LastName}".Trim();
        user.HasCompletedProfile = true;

        if (!string.IsNullOrEmpty(request.Street) ||
            !string.IsNullOrEmpty(request.City) ||
            !string.IsNullOrEmpty(request.State) ||
            !string.IsNullOrEmpty(request.PostalCode) ||
            !string.IsNullOrEmpty(request.Country))
        {
            var address = new Address
            {
                UserId = user.UserId,
                Street = request.Street ?? "",
                City = request.City ?? "",
                State = request.State ?? "",
                PostalCode = request.PostalCode ?? "",
                Country = request.Country ?? "",
                IsDefault = true
            };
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
