using ECommerce.Model.Dto.Request;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetProfile(int userId)
        {
            var result = await _profileService.GetProfileAsync(userId);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPut("{userId:int}/details")]
        public async Task<IActionResult> UpdateProfileDetails(int userId, [FromBody] CompleteProfileRequest request)
        {
            try
            {
                var result = await _profileService.UpdateProfileDetailsAsync(userId, request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{userId:int}/role")]
        public async Task<IActionResult> SetUserRole(int userId, [FromBody] SetRoleRequest request)
        {
            try
            {
                var result = await _profileService.SetUserRoleAsync(userId, request.Role);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public record SetRoleRequest(string Role);
}