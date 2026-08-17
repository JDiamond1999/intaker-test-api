using TaskTrackingSystem.Domain.Entities;

namespace TaskTrackingSystem.Domain.Repositories;

public interface ITaskCommentRepository : IRepository<TaskComment>
{
    Task<IReadOnlyList<TaskComment>> GetByTaskIdAsync(Guid sprintTaskId, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, int>> GetCountsByTaskIdsAsync(IReadOnlyCollection<Guid> sprintTaskIds, CancellationToken cancellationToken = default);
}
