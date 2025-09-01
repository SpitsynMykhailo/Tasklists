using TaskLists.Application.Common.Models;

namespace TaskLists.Application.TaskLists.Interfaces;

public interface ITaskListService
{
    Task<TaskListDto> CreateAsync(CreateTaskListRequest request, CancellationToken ct);
    Task<TaskListDto> UpdateAsync(Guid id, UpdateTaskListRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<TaskListDto> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<TaskListListItemDto>> GetPagedAsync(int page, int pageSize, CancellationToken ct);
    Task AddShareAsync(Guid id, Guid userIdToShare, CancellationToken ct);
    Task<IReadOnlyList<ShareDto>> GetSharesAsync(Guid id, CancellationToken ct);
    Task RemoveShareAsync(Guid id, Guid userIdToRemove, CancellationToken ct);
}
