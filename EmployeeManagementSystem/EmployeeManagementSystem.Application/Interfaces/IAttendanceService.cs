using EmployeeManagementSystem.Application.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Interfaces
{
    public interface IAttendanceService
    {
        Task<(bool Success, string Message)> MarkAttendanceAsync(int employeeId, System.DateTime? dateMarked = null);
        Task<List<AttendanceRecordDto>> GetAttendanceByEmployeeAsync(int employeeId);
        Task<List<AttendanceRecordDto>> GetAllAttendanceAsync();
    }
}
