using EmployeeManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reports;
        public ReportsController(IReportService reports) { _reports = reports; }

        // Manager can view team/company reports — currently returns company-level data.
        [Authorize(Roles = "Manager,Admin")]
        [HttpGet("attendance")]
        public async Task<IActionResult> Attendance([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var data = await _reports.GetCompanyAttendanceReportAsync(from, to);
            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("leave")]
        public async Task<IActionResult> Leaves([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var data = await _reports.GetCompanyLeaveReportAsync(from, to);
            return Ok(data);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> EmployeeSummary(int employeeId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var data = await _reports.GetEmployeeSummaryAsync(employeeId, from, to);
            if (data == null) return NotFound();
            return Ok(data);
        }
    }
}
