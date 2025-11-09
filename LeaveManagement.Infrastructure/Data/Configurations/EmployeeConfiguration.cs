using LeaveManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveManagement.Infrastructure.Data.Configurations;

class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        _ = builder.ToTable("Employees");

        _ = builder.HasKey(e => e.Id);

        _ = builder.Property(e => e.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

        _ = builder.Property(e => e.Email)
                   .IsRequired()
                   .HasMaxLength(100);

        _ = builder.Property(e => e.Password)
                   .IsRequired()
                   .HasMaxLength(500);

        _ = builder.Property(e => e.Department)
                   .IsRequired()
                   .HasMaxLength(50);

        _ = builder.Property(e => e.Role)
                   .IsRequired();


        _ = builder.HasIndex(e => e.Email)
                   .IsUnique()
                   .HasDatabaseName("IX_Employee_Email");

        _ = builder.HasMany(e => e.LeaveRequests)
                   .WithOne(l => l.Employee)
                   .HasForeignKey(l => l.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
    }
}
