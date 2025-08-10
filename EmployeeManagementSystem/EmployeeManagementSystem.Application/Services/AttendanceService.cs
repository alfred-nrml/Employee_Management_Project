using EmployeeManagementSystem.Application.DTOs.Attendance;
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
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _db;
        public AttendanceService(ApplicationDbContext db) { _db = db; }

        public async Task<(bool Success, string Message)> MarkAttendanceAsync(int employeeId, DateTime? dateMarked = null)
        {
            var date = (dateMarked ?? DateTime.UtcNow).Date;

            var exists = await _db.Attendances.AnyAsync(a => a.EmployeeId == employeeId && a.DateMarked.Date == date);
            if (exists) return (false, "Attendance already marked for this date");

            var attendance = new Domain.Models.Entities.Attendance
            {
                EmployeeId = employeeId,
                DateMarked = date
            };

            _db.Attendances.Add(attendance);
            await _db.SaveChangesAsync();
            return (true, "Attendance marked");
        }

        public async Task<List<AttendanceRecordDto>> GetAttendanceByEmployeeAsync(int employeeId)
        {
            return await _db.Attendances
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.DateMarked)
                .Select(a => new AttendanceRecordDto
                {
                    Id = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeUsername = a.Employee.Username,
                    DateMarked = a.DateMarked
                })
                .ToListAsync();
        }

        public async Task<List<AttendanceRecordDto>> GetAllAttendanceAsync()
        {
            return await _db.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.DateMarked)
                .Select(a => new AttendanceRecordDto
                {
                    Id = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeUsername = a.Employee.Username,
                    DateMarked = a.DateMarked
                })
                .ToListAsync();
        }
    }
}
