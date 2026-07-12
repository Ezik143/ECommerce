using ECommerce.Model.Dto.Request;

namespace ECommerce.Services;

public interface IProfileService
{
    Task<object> GetCurrentUserAsync(string supabaseUserId, string email, string name);
    Task<object> EnsureUserExistsAsync(string supabaseUserId, string email, string name);
    Task<object> UpdateProfileDetailsAsync(string supabaseUserId, CompleteProfileRequest request);
    Task<object> SetUserRoleAsync(string supabaseUserId, string role);
}