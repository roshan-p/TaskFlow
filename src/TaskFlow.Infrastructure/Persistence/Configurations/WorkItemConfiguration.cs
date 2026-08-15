using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public class WorkItemConfiguration : IEntityTypeConfiguration<WorkItem>
{
    public void Configure(EntityTypeBuilder<WorkItem> builder)
    {
        builder.ToTable("WorkItems");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Title).IsRequired().HasMaxLength(300);
        builder.Property(w => w.Description).HasMaxLength(4000);
        builder.Property(w => w.Status).IsRequired();
        builder.Property(w => w.Priority).IsRequired();
        builder.Property(w => w.CreatedAtUtc).IsRequired();

        builder.Property(w => w.AssigneeEmail)
            .HasConversion(
                email => email == null ? null : email.Value,
                value => value == null ? null : EmailAddress.Create(value))
            .HasMaxLength(320);

        builder.HasOne(w => w.Project)
            .WithMany()
            .HasForeignKey(w => w.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
