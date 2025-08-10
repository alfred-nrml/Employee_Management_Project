using EmployeeManagementSystem.Application.DTOs.Reports;
using EmployeeManagementSystem.Application.Interfaces;
using EmployeeManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _db;
        public ReportService(ApplicationDbContext db) { _db = db; }

        public async Task<List<ReportSummaryDto>> GetCompanyAttendanceReportAsync(DateTime? from = null, DateTime? to = null)
        {
            var fromDate = (from ?? DateTime.UtcNow.AddMonths(-1)).Date;
            var toDate = (to ?? DateTime.UtcNow).Date;

            var users = await _db.Users.ToListAsync();
            var list = new List<ReportSummaryDto>();

            foreach (var u in users)
            {
                var totalDays = (toDate - fromDate).Days + 1;
                var daysPresent = await _db.Attendances.CountAsync(a => a.EmployeeId == u.Id && a.DateMarked.Date >= fromDate && a.DateMarked.Date <= toDate);
                var leavesTaken = await _db.LeaveRequests.CountAsync(l => l.EmployeeId == u.Id && l.FromDate.Date >= fromDate && l.ToDate.Date <= toDate && l.Status == Domain.Models.Enums.LeaveRequestStatus.Approved);

                list.Add(new ReportSummaryDto
                {
                    EmployeeId = u.Id,
                    EmployeeUsername = u.Username,
                    TotalDays = totalDays,
                    DaysPresent = daysPresent,
                    DaysAbsent = Math.Max(0, totalDays - daysPresent),
                    TotalLeavesTaken = leavesTaken
                });
            }

            return list;
        }

        public async Task<List<ReportSummaryDto>> GetCompanyLeaveReportAsync(DateTime? from = null, DateTime? to = null)
        {
            // This returns similar structure but focusing on leaves per employee
            var fromDate = (from ?? DateTime.UtcNow.AddMonths(-1)).Date;
            var toDate = (to ?? DateTime.UtcNow).Date;

            var data = await _db.LeaveRequests
                .Where(l => l.FromDate.Date >= fromDate && l.ToDate.Date <= toDate)
                .GroupBy(l => l.EmployeeId)
                .Select(g => new
                {
                    EmployeeId = g.Key,
                    Count = g.Count(),
                    Username = g.FirstOrDefault().Employee.Username
                })
                .ToListAsync();

            var list = data.Select(d => new ReportSummaryDto
            {
                EmployeeId = d.EmployeeId,
                EmployeeUsername = d.Username,
                TotalLeavesTaken = d.Count
            }).ToList();

            return list;
        }

        public async Task<ReportSummaryDto> GetEmployeeSummaryAsync(int employeeId, DateTime? from = null, DateTime? to = null)
        {
            var fromDate = (from ?? DateTime.UtcNow.AddMonths(-1)).Date;
            var toDate = (to ?? DateTime.UtcNow).Date;

            var user = await _db.Users.FindAsync(employeeId);
            if (user == null) return null;

            var totalDays = (toDate - fromDate).Days + 1;
            var daysPresent = await _db.Attendances.CountAsync(a => a.EmployeeId == employeeId && a.DateMarked.Date >= fromDate && a.DateMarked.Date <= toDate);
            var leavesTaken = await _db.LeaveRequests.CountAsync(l => l.EmployeeId == employeeId && l.FromDate.Date >= fromDate && l.ToDate.Date <= toDate && l.Status == Domain.Models.Enums.LeaveRequestStatus.Approved);

            return new ReportSummaryDto
            {
                EmployeeId = user.Id,
                EmployeeUsername = user.Username,
                TotalDays = totalDays,
                DaysPresent = daysPresent,
                DaysAbsent = Math.Max(0, totalDays - daysPresent),
                TotalLeavesTaken = leavesTaken
            };
        }
    }
}
