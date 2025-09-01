using Microsoft.EntityFrameworkCore;
using TaskLists.Domain;

namespace TaskLists.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<TaskList> TaskLists => Set<TaskList>();
    public DbSet<TaskListShare> TaskListShares => Set<TaskListShare>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskList>(b => {
            b.ToTable("task_lists");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(255);
            b.Property(x => x.OwnerId).IsRequired();
            b.Property(x => x.CreatedDate).IsRequired();
            b.HasMany(x => x.Shares).WithOne(s => s.TaskList!).HasForeignKey(s => s.TaskListId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.OwnerId);
            b.HasIndex(x => x.CreatedDate);
        });

        modelBuilder.Entity<TaskListShare>(b => {
            b.ToTable("task_list_shares");
            b.HasKey(x => new { x.TaskListId, x.UserId });
            b.HasIndex(x => x.UserId);
        });
    }
}
