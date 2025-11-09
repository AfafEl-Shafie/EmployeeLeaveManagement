using LeaveManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveManagement.Infrastructure.Data.Configurations;

class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        _ = builder.ToTable("LeaveRequests");

        _ = builder.HasKey(e => e.Id);

        _ = builder.Property(e => e.EmployeeId)
                   .IsRequired();

        _ = builder.Property(e => e.StartDate)
                   .IsRequired()
                   .HasColumnType("date");

        _ = builder.Property(e => e.EndDate)
                   .IsRequired()
                   .HasColumnType("date");

        _ = builder.Property(e => e.Reason)
                   .IsRequired()
                   .HasMaxLength(500);

        _ = builder.Property(e => e.Status)
                   .IsRequired()
                   .HasConversion<int>();

        _ = builder.Property(e => e.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

        _ = builder.HasOne(e => e.Employee)
                   .WithMany(e => e.LeaveRequests)
                   .HasForeignKey(e => e.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
            

    }
}
