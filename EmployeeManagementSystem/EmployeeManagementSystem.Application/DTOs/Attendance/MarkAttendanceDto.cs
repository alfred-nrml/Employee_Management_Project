using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.DTOs.Attendance
{
    public class MarkAttendanceDto
    {
        // optional — controller will use token user id if absent
        public int? EmployeeId { get; set; }

        // optional: if null, service will use DateTime.UtcNow
        public DateTime? DateMarked { get; set; }
    }
}
