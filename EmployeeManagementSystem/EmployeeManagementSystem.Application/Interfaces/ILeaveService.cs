using EmployeeManagementSystem.Application.DTOs.Leave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Interfaces
{
    public interface ILeaveService
    {
        Task<(bool Success, string Message, LeaveRequestDto Data)> ApplyLeaveAsync(int employeeId, ApplyLeaveDto dto);
        Task<List<LeaveRequestDto>> GetLeavesByEmployeeAsync(int employeeId);
        Task<List<LeaveRequestDto>> GetAllLeavesAsync();
        Task<(bool Success, string Message)> ApproveLeaveAsync(int leaveId, int approverId);
        Task<(bool Success, string Message)> RejectLeaveAsync(int leaveId, int approverId);
    }
}
