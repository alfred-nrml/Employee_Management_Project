using EmployeeManagementSystem.Application.DTOs.Attendance;
using EmployeeManagementSystem.Application.Interfaces;
using EmployeeManagementSystem.Domain.Models.Entities;
using EmployeeManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendance;
        public AttendanceController(IAttendanceService attendance) { _attendance = attendance; }

        // Employee marks attendance
        [Authorize(Roles = "Employee")]
        [HttpPost("mark")]
        public async Task<IActionResult> Mark([FromBody] MarkAttendanceDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var empId = dto.EmployeeId ?? userId;
            var date = dto.DateMarked;

            var (success, message) = await _attendance.MarkAttendanceAsync(empId, date);
            if (!success) return BadRequest(new { error = message });
            return Ok(new { message });
        }

        // Employee view own attendance
        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> My()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var list = await _attendance.GetAttendanceByEmployeeAsync(userId);
            return Ok(list);
        }

        // Manager/Admin can view all attendance
        [Authorize(Roles = "Manager,Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            var list = await _attendance.GetAllAttendanceAsync();
            return Ok(list);
        }
    }
}
