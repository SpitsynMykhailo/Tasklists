namespace TaskLists.Domain;

public class TaskListShare
{
    public Guid TaskListId { get; set; }
    public Guid UserId { get; set; }
    public TaskList? TaskList { get; set; }
}
