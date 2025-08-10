using EmployeeManagementSystem.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Application.Interfaces
{
    public interface IUserService
    {
        // Register a new user
        Task<UserDto> RegisterAsync(RegisterUserDto registerDto);

        // Get user by ID
        Task<UserDto> GetUserByIdAsync(int id);

        // Get all users
        Task<IEnumerable<UserDto>> GetAllUsersAsync();

        // Promote a user to a new role
        Task<bool> PromoteToRoleAsync(int userId, string roleName);
    }
}
