using TaskLists.Domain;

namespace TaskLists.Application.TaskLists;

public interface ITaskListRepository
{
    Task<TaskList> AddAsync(TaskList entity, CancellationToken ct);
    Task UpdateAsync(TaskList entity, CancellationToken ct);
    Task DeleteAsync(TaskList entity, CancellationToken ct);
    Task<TaskList?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<TaskList> Items, int TotalCount)> GetPagedForUserAsync(Guid userId, int page, int pageSize, CancellationToken ct);
    Task<int> GetSharesCountAsync(Guid listId, CancellationToken ct);
    Task<bool> IsSharedWithAsync(Guid listId, Guid userId, CancellationToken ct);
    Task AddShareAsync(Guid listId, Guid userId, CancellationToken ct);
    Task RemoveShareAsync(Guid listId, Guid userId, CancellationToken ct);
    Task<IReadOnlyList<Guid>> GetSharesAsync(Guid listId, CancellationToken ct);
}
