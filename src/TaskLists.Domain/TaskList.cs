using System;
using System.Collections.Generic;

namespace TaskLists.Domain;

public class TaskList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public ICollection<TaskListShare> Shares { get; set; } = new List<TaskListShare>();
}
