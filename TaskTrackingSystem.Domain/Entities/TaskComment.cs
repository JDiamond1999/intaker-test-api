using TaskTrackingSystem.Domain.Common;

namespace TaskTrackingSystem.Domain.Entities;

public class TaskComment : BaseEntity
{
    public string Body { get; set; } = string.Empty;

    public Guid SprintTaskId { get; set; }
    public SprintTask SprintTask { get; set; } = null!;

    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
}
