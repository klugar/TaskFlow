using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

// This is a JOIN table — it connects Users to Projects
// One user can be in many projects, one project has many users
public class ProjectMember : BaseEntity
{
    public int UserId { get; set; }
    public int ProjectId { get; set; }
    public string Role { get; set; } = "Member"; // "Owner" or "Member"

    // Navigation properties
    public User User { get; set; } = null!;
    public Project Project { get; set; } = null!;
}