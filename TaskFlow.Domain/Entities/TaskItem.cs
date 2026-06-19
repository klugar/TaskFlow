using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkStatus Status { get; set; } = WorkStatus.Todo;  // ← updated
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }

    public int ProjectId { get; set; }
    public int? AssignedToUserId { get; set; }

    public Project Project { get; set; } = null!;
    public User? AssignedTo { get; set; }
}