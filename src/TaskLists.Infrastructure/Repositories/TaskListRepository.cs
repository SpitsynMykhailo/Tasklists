using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskLists.Application.TaskLists;
using TaskLists.Domain;
using TaskLists.Infrastructure.Data;

namespace TaskLists.Infrastructure.Repositories;

public class TaskListRepository : ITaskListRepository
{
    private readonly AppDbContext _db;

    public TaskListRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TaskList> AddAsync(TaskList entity, CancellationToken ct)
    {
        _db.TaskLists.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(TaskList entity, CancellationToken ct)
    {
        _db.TaskLists.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(TaskList entity, CancellationToken ct)
    {
        _db.TaskLists.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task<TaskList?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return _db.TaskLists.Include(t => t.Shares).FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<(IReadOnlyList<TaskList> Items, int TotalCount)> GetPagedForUserAsync(Guid userId, int page, int pageSize, CancellationToken ct)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var query = _db.TaskLists
            .Where(t => t.OwnerId == userId || _db.TaskListShares.Any(s => s.TaskListId == t.Id && s.UserId == userId))
            .OrderByDescending(t => t.CreatedDate);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<int> GetSharesCountAsync(Guid listId, CancellationToken ct)
    {
        return _db.TaskListShares.CountAsync(s => s.TaskListId == listId, ct);
    }

    public Task<bool> IsSharedWithAsync(Guid listId, Guid userId, CancellationToken ct)
    {
        return _db.TaskListShares.AnyAsync(s => s.TaskListId == listId && s.UserId == userId, ct);
    }

    public async Task AddShareAsync(Guid listId, Guid userId, CancellationToken ct)
    {
        _db.TaskListShares.Add(new TaskListShare { TaskListId = listId, UserId = userId });
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoveShareAsync(Guid listId, Guid userId, CancellationToken ct)
    {
        var entity = await _db.TaskListShares.FindAsync(new object?[]{ listId, userId }, ct);
        if (entity != null)
        {
            _db.TaskListShares.Remove(entity);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<Guid>> GetSharesAsync(Guid listId, CancellationToken ct)
    {
        return await _db.TaskListShares.Where(s => s.TaskListId == listId).Select(s => s.UserId).ToListAsync(ct);
    }
}
