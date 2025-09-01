namespace TaskLists.Application.TaskLists;

public record TaskListDto(Guid Id, string Name, Guid OwnerId, DateTime CreatedDate);
public record CreateTaskListRequest(string Name) : ITaskListValidator;
public record UpdateTaskListRequest(string Name) : ITaskListValidator;
public record ShareWithUserRequest(Guid UserId);
public record ShareDto(Guid UserId);
public record TaskListListItemDto(Guid Id, string Name);
