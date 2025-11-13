using CompanyPortal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CompanyPortal.Infrastructure.Configurations;

public class SalaryConfiguration : IEntityTypeConfiguration<Salary>
{
    public void Configure(EntityTypeBuilder<Salary> builder)
    {
        
        builder.Property(s => s.Id)
            .HasMaxLength(26)
            .ValueGeneratedNever();
        
        builder.Property(s => s.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2);
        
        builder.Property(s => s.LastUpdated)
            .IsRequired();

        builder.HasIndex(s => s.EmployeeId).IsUnique();

        // Employee relationship
        builder.HasOne(s => s.Employee)
            .WithOne(e => e.Salary)
            .HasForeignKey<Salary>(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
