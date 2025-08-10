using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.DTOs.Reports
{
    public class ReportSummaryDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeUsername { get; set; }
        public int TotalDays { get; set; }
        public int DaysPresent { get; set; }
        public int DaysAbsent { get; set; }
        public int TotalLeavesTaken { get; set; }
    }
}
