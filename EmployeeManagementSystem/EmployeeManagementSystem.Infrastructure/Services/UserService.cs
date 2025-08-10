using EmployeeManagementSystem.Domain.Models.Entities;
using EmployeeManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Infrastructure.Services
{
    public interface IUserService
    {
        Task<User> RegisterAsync(string username, string email, string password);
        Task<User> AuthenticateAsync(string email, string password);
        Task AssignRoleAsync(int userId, Domain.Models.Enums.RoleType role);
        Task<List<string>> GetUserRolesAsync(int userId);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _db;

        public UserService(ApplicationDbContext db) { _db = db; }

        public async Task<User> RegisterAsync(string username, string email, string password)
        {
            if (await _db.Users.AnyAsync(u => u.Email == email))
                throw new Exception("Email already registered");

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Default role: Employee
            var role = await _db.Roles.FirstAsync(r => r.Name == Domain.Models.Enums.RoleType.Employee);
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            await _db.SaveChangesAsync();

            return user;
        }

        public async Task<User> AuthenticateAsync(string email, string password)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;
            return user;
        }

        public async Task AssignRoleAsync(int userId, Domain.Models.Enums.RoleType role)
        {
            var roleEntity = await _db.Roles.FirstAsync(r => r.Name == role);
            if (!await _db.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleEntity.Id))
            {
                _db.UserRoles.Add(new UserRole { UserId = userId, RoleId = roleEntity.Id });
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<string>> GetUserRolesAsync(int userId)
        {
            return await _db.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role.Name.ToString())
                .ToListAsync();
        }
    }
}
