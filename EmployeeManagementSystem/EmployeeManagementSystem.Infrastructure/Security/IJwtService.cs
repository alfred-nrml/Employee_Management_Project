using EmployeeManagementSystem.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Infrastructure.Security
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
