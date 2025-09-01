using TaskLists.Application.Common.Exceptions;
using TaskLists.Application.Common.Models;
using TaskLists.Domain;
using TaskLists.Application.TaskLists.Interfaces;

namespace TaskLists.Application.TaskLists;

public class TaskListService : ITaskListService
{
    private readonly ITaskListRepository _repo;
    private readonly ICurrentUser _current;

    public TaskListService(ITaskListRepository repo, ICurrentUser current)
    {
        _repo = repo;
        _current = current;
    }

    private async Task<TaskList> GetAccessibleAsync(Guid id, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Task list not found.");
        var userId = _current.UserId;
        var hasAccess = entity.OwnerId == userId || await _repo.IsSharedWithAsync(id, userId, ct);
        if (!hasAccess) throw new ForbiddenException("You don't have access to this task list.");
        return entity;
    }

    public async Task<TaskListDto> CreateAsync(CreateTaskListRequest request, CancellationToken ct)
    {
        var entity = new TaskList
        {
            Name = request.Name,
            OwnerId = _current.UserId,
            CreatedDate = DateTime.UtcNow
        };
        var saved = await _repo.AddAsync(entity, ct);
        return new TaskListDto(saved.Id, saved.Name, saved.OwnerId, saved.CreatedDate);
    }

    public async Task<TaskListDto> UpdateAsync(Guid id, UpdateTaskListRequest request, CancellationToken ct)
    {
        var entity = await GetAccessibleAsync(id, ct);
        entity.Name = request.Name;
        await _repo.UpdateAsync(entity, ct);
        return new TaskListDto(entity.Id, entity.Name, entity.OwnerId, entity.CreatedDate);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Task list not found.");
        if (entity.OwnerId != _current.UserId) throw new ForbiddenException("Only the owner can delete the task list.");
        await _repo.DeleteAsync(entity, ct);
    }

    public async Task<TaskListDto> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await GetAccessibleAsync(id, ct);
        return new TaskListDto(entity.Id, entity.Name, entity.OwnerId, entity.CreatedDate);
    }

    public async Task<PagedResult<TaskListListItemDto>> GetPagedAsync(int page, int pageSize, CancellationToken ct)
    {
        var (items, total) = await _repo.GetPagedForUserAsync(_current.UserId, page, pageSize, ct);
        var mapped = items.Select(i => new TaskListListItemDto(i.Id, i.Name)).ToList();
        return new PagedResult<TaskListListItemDto>(mapped, page, pageSize, total);
    }

    public async Task AddShareAsync(Guid id, Guid userIdToShare, CancellationToken ct)
    {
        var entity = await GetAccessibleAsync(id, ct);
        var sharesCount = await _repo.GetSharesCountAsync(id, ct);
        if (sharesCount >= 3) throw new ForbiddenException("This task list is already shared with the maximum number of users (3).");
        if (userIdToShare == entity.OwnerId) return;
        var alreadyShared = await _repo.IsSharedWithAsync(id, userIdToShare, ct);
        if (alreadyShared) return;
        await _repo.AddShareAsync(id, userIdToShare, ct);
    }

    public async Task<IReadOnlyList<ShareDto>> GetSharesAsync(Guid id, CancellationToken ct)
    {
        var _ = await GetAccessibleAsync(id, ct);
        var users = await _repo.GetSharesAsync(id, ct);
        return users.Select(u => new ShareDto(u)).ToList();
    }

    public async Task RemoveShareAsync(Guid id, Guid userIdToRemove, CancellationToken ct)
    {
        var _ = await GetAccessibleAsync(id, ct);
        await _repo.RemoveShareAsync(id, userIdToRemove, ct);
    }
}
