using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Api.Filters;
using TaskFlow.Application.DTOs.Tasks.CreateTaskDto;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Application.DTOs.Tasks.TaskResponseDto;
using TaskFlow.Application.DTOs.Tasks.UpdateTaskDto;
namespace TaskFlow.Api.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // Create Task
        [HttpPost]
        [ServiceFilter(typeof(AuditFilter))]
        public async Task<IActionResult> Create(
            [FromBody] CreateTaskDto request)
        {
            await _taskService.CreateAsync(request);

            return Ok(new
            {
                message = "Task created successfully"
            });
        }

        // Get all tasks for current user
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var tasks = await _taskService.GetUserTasksAsync(userId);

            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var task = await _taskService.GetByIdAsync(id, userId);

            if (task == null)
                return NotFound(new { message = "Task not found" });

            return Ok(task);
        }

        [HttpPut("{id:int}")]
        [ServiceFilter(typeof(AuditFilter))]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTaskDto request)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var updated = await _taskService.UpdateAsync(id, userId, request);

            if (!updated)
                return NotFound(new { message = "Task or project not found" });

            return Ok(new { message = "Task updated successfully" });
        }

    }

}
