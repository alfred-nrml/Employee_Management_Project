using EmployeeManagementSystem.Domain.Models.Enums;
using EmployeeManagementSystem.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;
        public UsersController(IUserService users) { _users = users; }

        [Authorize(Roles = "Admin")]
        [HttpPost("promote/{userId}")]
        public async Task<IActionResult> PromoteToManager(int userId)
        {
            await _users.AssignRoleAsync(userId, RoleType.Manager);
            return Ok(new { message = "Promoted to Manager" });
        }
    }
}
