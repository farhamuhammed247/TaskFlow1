using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Filters;
using TaskFlow.Application.DTOs.Projects.CreateProjectDto;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // Create New Project
        [HttpPost]
        [ServiceFilter(typeof(AuditFilter))]
        public async Task<IActionResult> Create(
            [FromBody] CreateProjectDto request)
        {
            // Get logged-in user ID from JWT
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            // Create project
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description ?? string.Empty,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            var createdProject =
                await _projectService.CreateAsync(project);

            return CreatedAtAction(
                nameof(GetMyProjects),
                new { },
                new
                {
                    createdProject.Id,
                    createdProject.Name,
                    createdProject.Description,
                    createdProject.CreatedAt
                });
        }

        // Get Current User Projects
        [HttpGet("my-projects")]
        public async Task<IActionResult> GetMyProjects()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var projects =
                await _projectService.GetUserProjectsAsync(userId);

            return Ok(projects);
        }
    }
}