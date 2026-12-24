using ECommerce.Model.Dto.Request;
using ECommerce.Model.Entity;

namespace ECommerce.Services;

public interface IProfileService
{
    Task<User?> GetProfileAsync(int userId);
    Task<object> UpdateProfileDetailsAsync(int userId, CompleteProfileRequest request);
    Task<object> SetUserRoleAsync(int userId, string role);
}