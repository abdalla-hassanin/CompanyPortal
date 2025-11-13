using CompanyPortal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CompanyPortal.Infrastructure.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        
        builder.Property(lr => lr.Id)
            .HasMaxLength(26)
            .ValueGeneratedNever();
        
        builder.Property(lr => lr.StartDate)
            .IsRequired();
        
        builder.Property(lr => lr.EndDate)
            .IsRequired();
        
        builder.Property(lr => lr.Status)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(lr => lr.CreatedAt)
            .IsRequired();
        
        builder.Property(lr => lr.Reason)
            .HasMaxLength(500);

        builder.HasIndex(lr => lr.EmployeeId);
        builder.HasIndex(lr => lr.Status);
        builder.HasIndex(lr => new { lr.StartDate, lr.EndDate });

        // Employee relationship
        builder.HasOne(lr => lr.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(lr => lr.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
