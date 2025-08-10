using EmployeeManagementSystem.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Interfaces
{
    public interface IAuthService
    {
        // Login and return JWT token + user info
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    }
}
