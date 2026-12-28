using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.DTOs.Tasks.CreateTaskDto;
using TaskFlow.Application.DTOs.Tasks.TaskResponseDto;
using TaskFlow.Application.DTOs.Tasks.UpdateTaskDto;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task CreateAsync(CreateTaskDto request)
        {
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                Priority = request.Priority,
                DueDate = request.DueDate,
                ProjectId = request.ProjectId,
                CategoryId = request.CategoryId
            };

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskResponseDto>> GetUserTasksAsync(int userId)
        {
            var tasks = await _taskRepository.GetUserTasksAsync(userId);

            return tasks.Select(task => new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                CategoryId = task.CategoryId,
                CategoryName = task.Category?.Name
            });
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int taskId, int userId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId, userId);

            if (task == null)
                return null;

            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                CategoryId = task.CategoryId,
                CategoryName = task.Category?.Name
            };
        }

        public async Task<bool> UpdateAsync(
            int taskId,
            int userId,
            UpdateTaskDto request)
        {
            var task = await _taskRepository.GetByIdAsync(taskId, userId);

            if (task == null)
                return false;

            var project = await _taskRepository.GetProjectForUserAsync(
                request.ProjectId, userId);

            if (project == null)
                return false;

            task.Title = request.Title;
            task.Description = request.Description;
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.ProjectId = request.ProjectId;
            task.CategoryId = request.CategoryId;

            await _taskRepository.UpdateAsync(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
    }
