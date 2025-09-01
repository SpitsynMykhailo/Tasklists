using System;

namespace TaskLists.Application.TaskLists;

public interface ICurrentUser
{
    Guid UserId { get; }
}
