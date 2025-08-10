using EmployeeManagementSystem.Application.DTOs.Leave;
using EmployeeManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leave;
        public LeaveController(ILeaveService leave) { _leave = leave; }

        [Authorize(Roles = "Employee")]
        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplyLeaveDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var empId = dto.EmployeeId ?? userId;

            var (success, message, data) = await _leave.ApplyLeaveAsync(empId, dto);
            if (!success) return BadRequest(new { error = message });
            return Ok(data);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> My()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var list = await _leave.GetLeavesByEmployeeAsync(userId);
            return Ok(list);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            var list = await _leave.GetAllLeavesAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var approverIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(approverIdStr, out var approverId)) return Unauthorized();

            var (success, message) = await _leave.ApproveLeaveAsync(id, approverId);
            if (!success) return BadRequest(new { error = message });
            return Ok(new { message });
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var approverIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(approverIdStr, out var approverId)) return Unauthorized();

            var (success, message) = await _leave.RejectLeaveAsync(id, approverId);
            if (!success) return BadRequest(new { error = message });
            return Ok(new { message });
        }
    }
}
