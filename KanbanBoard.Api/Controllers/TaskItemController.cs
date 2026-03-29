using KanbanBoard.Application.TaskItems;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TaskItemController(ITaskItemService taskItemService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<TaskItemDto>> Get()
    {
        return await taskItemService.GetAll();
    }

    [HttpGet("{id}")]
    public async Task<TaskItemDto> Get(Ulid id)
    {
        return await taskItemService.GetAsync(id);
    }

    [HttpPost]
    public async Task Post(TaskItemDto dto)
    {
        await taskItemService.CreateAsync(dto);
    }

    [HttpPut]
    public async Task Put(TaskItemDto dto)
    {
        await taskItemService.UpdateAsync(dto);
    }

    [HttpDelete("{id}")]
    public async Task Delete(Ulid id)
    {
        await taskItemService.DeleteAsync(id);
    }
}
