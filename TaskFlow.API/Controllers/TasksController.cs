using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    // GET api/tasks/project/5
    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(projectId);

        var result = tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status.ToString(),
            Priority = t.Priority.ToString(),
            DueDate = t.DueDate,
            ProjectId = t.ProjectId,
            AssignedToName = t.AssignedTo?.FullName
        });

        return Ok(result);
    }

    // GET api/tasks/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
            return NotFound($"Task with id {id} not found.");

        return Ok(new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            Priority = task.Priority.ToString(),
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            AssignedToName = task.AssignedTo?.FullName
        });
    }

    // POST api/tasks
    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            AssignedToUserId = dto.AssignedToUserId
        };

        await _taskRepository.CreateAsync(task);

        return CreatedAtAction(nameof(GetById),
            new { id = task.Id },
            new { message = "Task created.", id = task.Id });
    }

    // PATCH api/tasks/5/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateTaskStatusDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
            return NotFound($"Task with id {id} not found.");

        await _taskRepository.UpdateStatusAsync(id, dto.Status);

        return Ok(new { message = "Task status updated." });
    }

    // DELETE api/tasks/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
            return NotFound($"Task with id {id} not found.");

        await _taskRepository.DeleteAsync(id);

        return Ok(new { message = "Task deleted." });
    }
}