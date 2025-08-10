using EmployeeManagementSystem.Application.DTOs.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Interfaces
{
    public interface IReportService
    {
        Task<List<ReportSummaryDto>> GetCompanyAttendanceReportAsync(DateTime? from = null, DateTime? to = null);
        Task<List<ReportSummaryDto>> GetCompanyLeaveReportAsync(DateTime? from = null, DateTime? to = null);
        Task<ReportSummaryDto> GetEmployeeSummaryAsync(int employeeId, DateTime? from = null, DateTime? to = null);
    }
}
