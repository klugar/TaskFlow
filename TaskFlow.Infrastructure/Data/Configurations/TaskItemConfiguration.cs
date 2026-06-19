using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Data.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        // Store enum as string in DB — easier to read than numbers
        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasDefaultValue(WorkStatus.Todo);

        builder.Property(t => t.Priority)
            .HasConversion<string>()
            .HasDefaultValue(TaskPriority.Medium);

        // A task is optionally assigned to a user
        builder.HasOne(t => t.AssignedTo)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull); // if user deleted, task becomes unassigned
    }
}