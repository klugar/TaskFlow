using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // ← all endpoints require a valid JWT token
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;

    public ProjectsController(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    // GET api/projects
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectRepository.GetAllAsync();

        var result = projects.Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DueDate = p.DueDate,
            MemberCount = p.Members.Count,
            TaskCount = p.Tasks.Count
        });

        return Ok(result);
    }

    // GET api/projects/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound($"Project with id {id} not found.");

        return Ok(new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            DueDate = project.DueDate,
            MemberCount = project.Members.Count,
            TaskCount = project.Tasks.Count
        });
    }

    // POST api/projects
    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            DueDate = dto.DueDate
        };

        await _projectRepository.CreateAsync(project);

        return CreatedAtAction(nameof(GetById),
            new { id = project.Id },
            new { message = "Project created.", id = project.Id });
    }

    // PUT api/projects/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound($"Project with id {id} not found.");

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.DueDate = dto.DueDate;

        await _projectRepository.UpdateAsync(project);

        return Ok(new { message = "Project updated." });
    }

    // DELETE api/projects/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound($"Project with id {id} not found.");

        await _projectRepository.DeleteAsync(id);

        return Ok(new { message = "Project deleted." });
    }
}