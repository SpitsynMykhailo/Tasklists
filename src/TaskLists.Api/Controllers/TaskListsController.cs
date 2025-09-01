using Microsoft.AspNetCore.Mvc;
using TaskLists.Application.TaskLists;
using TaskLists.Application.Common.Models;
using TaskLists.Application.TaskLists.Interfaces;

namespace TaskLists.Api.Controllers;

[ApiController]
[Route("api/tasklists")]
public class TaskListsController : ControllerBase
{
    private readonly ITaskListService _service;

    public TaskListsController(ITaskListService service)
    {
        _service = service;
    }

    /// <summary>
    /// Створює новий список задач для поточного користувача.
    /// </summary>
    /// <remarks>
    /// Приклад запиту:
    /// POST /api/tasklists
    /// {
    ///   "name": "Мій список"
    /// }
    /// </remarks>
    /// <param name="request">Модель з назвою списку (1–255 символів)</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="201">Список створено</response>
    /// <response code="400">Некоректні дані</response>
    [HttpPost]
    public async Task<ActionResult<TaskListDto>> Create([FromBody] CreateTaskListRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Повертає сторінку списків задач (id та назва), відсортованих від нових до старих.
    /// </summary>
    /// <param name="page">Номер сторінки (починаючи з 1)</param>
    /// <param name="pageSize">Кількість елементів на сторінці</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="200">Повернено сторінку списків</response>
    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskListListItemDto>>> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _service.GetPagedAsync(page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>
    /// Повертає один список задач за ідентифікатором.
    /// </summary>
    /// <param name="id">Ідентифікатор списку</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="200">Список знайдено</response>
    /// <response code="403">Немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskListDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Оновлює назву списку задач.
    /// </summary>
    /// <param name="id">Ідентифікатор списку</param>
    /// <param name="request">Нова назва списку</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="200">Список оновлено</response>
    /// <response code="403">Немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskListDto>> Update([FromRoute] Guid id, [FromBody] UpdateTaskListRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Видаляє список задач.
    /// </summary>
    /// <param name="id">Ідентифікатор списку</param>
    /// <param name="ct">Токен відміни</param>
    /// <response code="204">Список видалено</response>
    /// <response code="403">Немає доступу</response>
    /// <response code="404">Список не знайдено</response>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
