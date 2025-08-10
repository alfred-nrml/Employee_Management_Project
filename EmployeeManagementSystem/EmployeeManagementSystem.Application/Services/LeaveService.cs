using EmployeeManagementSystem.Application.DTOs.Leave;
using EmployeeManagementSystem.Application.Interfaces;
using EmployeeManagementSystem.Domain.Models.Enums;
using EmployeeManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ApplicationDbContext _db;
        public LeaveService(ApplicationDbContext db) { _db = db; }

        public async Task<(bool Success, string Message, LeaveRequestDto Data)> ApplyLeaveAsync(int employeeId, ApplyLeaveDto dto)
        {
            if (dto.FromDate.Date > dto.ToDate.Date)
                return (false, "FromDate cannot be after ToDate", null);

            var leave = new Domain.Models.Entities.LeaveRequest
            {
                EmployeeId = employeeId,
                FromDate = dto.FromDate.Date,
                ToDate = dto.ToDate.Date,
                Reason = dto.Reason,
                Status = LeaveRequestStatus.Pending
            };

            _db.LeaveRequests.Add(leave);
            await _db.SaveChangesAsync();

            var outDto = new LeaveRequestDto
            {
                Id = leave.Id,
                EmployeeId = leave.EmployeeId,
                EmployeeUsername = (await _db.Users.FindAsync(leave.EmployeeId))?.Username,
                FromDate = leave.FromDate,
                ToDate = leave.ToDate,
                Reason = leave.Reason,
                Status = leave.Status.ToString(),
                ApproverId = leave.ApproverId
            };

            return (true, "Leave applied", outDto);
        }

        public async Task<List<LeaveRequestDto>> GetLeavesByEmployeeAsync(int employeeId)
        {
            return await _db.LeaveRequests
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.FromDate)
                .Select(l => new LeaveRequestDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeUsername = l.Employee.Username,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Reason = l.Reason,
                    Status = l.Status.ToString(),
                    ApproverId = l.ApproverId
                }).ToListAsync();
        }

        public async Task<List<LeaveRequestDto>> GetAllLeavesAsync()
        {
            return await _db.LeaveRequests
                .OrderByDescending(l => l.FromDate)
                .Select(l => new LeaveRequestDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeUsername = l.Employee.Username,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Reason = l.Reason,
                    Status = l.Status.ToString(),
                    ApproverId = l.ApproverId
                }).ToListAsync();
        }

        public async Task<(bool Success, string Message)> ApproveLeaveAsync(int leaveId, int approverId)
        {
            var lr = await _db.LeaveRequests.FindAsync(leaveId);
            if (lr == null) return (false, "Leave not found");
            if (lr.Status != LeaveRequestStatus.Pending) return (false, "Only pending leaves can be approved");

            lr.Status = LeaveRequestStatus.Approved;
            lr.ApproverId = approverId;
            await _db.SaveChangesAsync();
            return (true, "Leave approved");
        }

        public async Task<(bool Success, string Message)> RejectLeaveAsync(int leaveId, int approverId)
        {
            var lr = await _db.LeaveRequests.FindAsync(leaveId);
            if (lr == null) return (false, "Leave not found");
            if (lr.Status != LeaveRequestStatus.Pending) return (false, "Only pending leaves can be rejected");

            lr.Status = LeaveRequestStatus.Rejected;
            lr.ApproverId = approverId;
            await _db.SaveChangesAsync();
            return (true, "Leave rejected");
        }
    }
}
