using Microsoft.AspNetCore.Mvc;
using TaskLists.Application.TaskLists;
using TaskLists.Application.TaskLists.Interfaces;

namespace TaskLists.Api.Controllers;

/// <summary>
/// Операції шарингу списків задач (додавання/перегляд/видалення доступів).
/// </summary>
[ApiController]
[Route("api/tasklists/{listId:guid}/shares")]
public class TaskListSharesController : ControllerBase
{
    private readonly ITaskListService _service;

    public TaskListSharesController(ITaskListService service)
    {
        _service = service;
    }

    /// <summary>
    /// Додає зв’язок (шаринг) списку задач з указаним користувачем.
    /// </summary>
    /// <remarks>
    /// Тіло запиту:
    /// {
    ///   "userId": "22222222-2222-2222-2222-222222222222"
    /// }
    /// Ліміт: не більше 3 користувачів. Заборонено додавати власника або дублювати доступ.
    /// Доступ до операції: власник або користувач, що вже має доступ.
    /// </remarks>
    /// <param name="listId">Ідентифікатор списку задач</param>
    /// <param name="request">Користувач, якому надається доступ</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="204">Доступ надано</response>
    /// <response code="400">Некоректний запит (власник/дублікат)</response>
    /// <response code="403">Перевищено ліміт або немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddShare([FromRoute] Guid listId, [FromBody] ShareWithUserRequest request, CancellationToken ct)
    {
        await _service.AddShareAsync(listId, request.UserId, ct);
        return NoContent();
    }

    /// <summary>
    /// Повертає всіх користувачів, яким надано доступ до списку.
    /// </summary>
    /// <param name="listId">Ідентифікатор списку задач</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="200">Масив користувачів, яким надано доступ</response>
    /// <response code="403">Немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ShareDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ShareDto>>> GetShares([FromRoute] Guid listId, CancellationToken ct)
    {
        var result = await _service.GetSharesAsync(listId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Прибирає доступ користувача до списку задач.
    /// </summary>
    /// <param name="listId">Ідентифікатор списку задач</param>
    /// <param name="userId">Користувач, у якого забираємо доступ</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="204">Доступ прибрано</response>
    /// <response code="403">Немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpDelete("{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveShare([FromRoute] Guid listId, [FromRoute] Guid userId, CancellationToken ct)
    {
        await _service.RemoveShareAsync(listId, userId, ct);
        return NoContent();
    }
}
