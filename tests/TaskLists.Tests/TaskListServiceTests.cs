using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskLists.Application.TaskLists;
using TaskLists.Infrastructure.Data;
using TaskLists.Infrastructure.Repositories;
using Xunit;

public class TaskListServiceTests
{
    private class TestCurrentUser : ICurrentUser
    {
        public Guid UserId { get; set; }
    }

    private static (TaskListService svc, AppDbContext db, TestCurrentUser current) Build()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        var repo = new TaskListRepository(db);
        var current = new TestCurrentUser { UserId = Guid.NewGuid() };
        var svc = new TaskListService(repo, current);
        return (svc, db, current);
    }

    [Fact]
    public async Task OwnerCanDelete_List()
    {
        var (svc, db, current) = Build();
        var created = await svc.CreateAsync(new CreateTaskListRequest("My List"), CancellationToken.None);
        await svc.DeleteAsync(created.Id, CancellationToken.None);
        var found = await db.TaskLists.FindAsync(created.Id);
        found.Should().BeNull();
    }

    [Fact]
    public async Task OnlyOwnerCanDelete()
    {
        var (svc, db, current) = Build();
        var created = await svc.CreateAsync(new CreateTaskListRequest("List"), CancellationToken.None);
        current.UserId = Guid.NewGuid(); // switch user
        await Assert.ThrowsAsync<TaskLists.Application.Common.Exceptions.ForbiddenException>(() => svc.DeleteAsync(created.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ShareLimit_IsThree()
    {
        var (svc, db, current) = Build();
        var created = await svc.CreateAsync(new CreateTaskListRequest("List"), CancellationToken.None);
        await svc.AddShareAsync(created.Id, Guid.NewGuid(), CancellationToken.None);
        await svc.AddShareAsync(created.Id, Guid.NewGuid(), CancellationToken.None);
        await svc.AddShareAsync(created.Id, Guid.NewGuid(), CancellationToken.None);
        await Assert.ThrowsAsync<TaskLists.Application.Common.Exceptions.ForbiddenException>(() => svc.AddShareAsync(created.Id, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task GetPaged_FiltersByAccess()
    {
        var (svc, db, current) = Build();

        // Current owns 1
        var own = await svc.CreateAsync(new CreateTaskListRequest("Own"), CancellationToken.None);

        // Other user creates 1 not shared
        var other = Guid.NewGuid();
        var repo = new TaskListRepository(db);
        var tempSvc = new TaskListService(repo, new TestCurrentUser{ UserId = other });
        var foreign = await tempSvc.CreateAsync(new CreateTaskListRequest("Foreign"), CancellationToken.None);

        // Other shares another list
        var shared = await tempSvc.CreateAsync(new CreateTaskListRequest("Shared"), CancellationToken.None);
        await tempSvc.AddShareAsync(shared.Id, current.UserId, CancellationToken.None);

        var paged = await svc.GetPagedAsync(1, 10, CancellationToken.None);
        paged.Items.Should().HaveCount(2);
    }
}
