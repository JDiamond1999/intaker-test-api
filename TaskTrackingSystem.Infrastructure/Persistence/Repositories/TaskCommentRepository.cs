using Microsoft.EntityFrameworkCore;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Infrastructure.Persistence.Repositories;

public class TaskCommentRepository : Repository<TaskComment>, ITaskCommentRepository
{
    public TaskCommentRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<TaskComment>> GetByTaskIdAsync(Guid sprintTaskId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(c => c.SprintTaskId == sprintTaskId)
            .Include(c => c.Author)
            .OrderBy(c => c.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, int>> GetCountsByTaskIdsAsync(IReadOnlyCollection<Guid> sprintTaskIds, CancellationToken cancellationToken = default)
    {
        if (sprintTaskIds.Count == 0)
            return new Dictionary<Guid, int>();

        var counts = await DbSet
            .Where(c => sprintTaskIds.Contains(c.SprintTaskId))
            .GroupBy(c => c.SprintTaskId)
            .Select(g => new { SprintTaskId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return counts.ToDictionary(x => x.SprintTaskId, x => x.Count);
    }
}
