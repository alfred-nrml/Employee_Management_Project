using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.DTOs.User
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string Username { get; set; } // required for AuthService
        public string Email { get; set; } // required for AuthService
        public UserDto User { get; set; }
    }
}
