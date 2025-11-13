using CompanyPortal.Domain.Entities;
using CompanyPortal.Infrastructure.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CompanyPortal.Infrastructure.Context;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
        modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        modelBuilder.ApplyConfiguration(new SalaryConfiguration());
        modelBuilder.ApplyConfiguration(new LeaveRequestConfiguration());


        // Seed Roles with specific IDs to prevent duplicates
        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = Ulid.NewUlid().ToString(),
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = Ulid.NewUlid().ToString()
            },
            new IdentityRole
            {
                Id = Ulid.NewUlid().ToString(),
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = Ulid.NewUlid().ToString()
            }
        );
    }
}