using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace EmployeeManagementSystem.Infrastructure.Data
{
    
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }


            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
            public DbSet<UserRole> UserRoles { get; set; }
            public DbSet<Attendance> Attendances { get; set; }
            public DbSet<LeaveRequest> LeaveRequests { get; set; }

        // Entity configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER - USERROLE (1-to-many)
            modelBuilder.Entity<UserRole>()
            .HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique();

            // Attendance relationship
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LeaveRequest>()
         .HasOne(lr => lr.Employee)
         .WithMany(u => u.LeaveRequests)
         .HasForeignKey(lr => lr.EmployeeId)
         .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LeaveRequest>()
         .HasOne(lr => lr.Approver)
         .WithMany(u => u.ApprovedLeaveRequests)
         .HasForeignKey(lr => lr.ApproverId)
         .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Role>().HasData(
               new Role { Id = 1, Name = Domain.Models.Enums.RoleType.Admin },
               new Role { Id = 2, Name = Domain.Models.Enums.RoleType.Manager },
               new Role { Id = 3, Name = Domain.Models.Enums.RoleType.Employee }
           );




        }      
    }
}
