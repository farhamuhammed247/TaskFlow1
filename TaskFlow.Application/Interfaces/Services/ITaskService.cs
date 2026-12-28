using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.DTOs.Tasks.CreateTaskDto;
using TaskFlow.Domain.Entities;
using TaskFlow.Application.DTOs.Tasks.TaskResponseDto;
using TaskFlow.Application.DTOs.Tasks.UpdateTaskDto;
namespace TaskFlow.Application.Interfaces.Services
{
    public interface ITaskService
    {
        Task CreateAsync(CreateTaskDto request);

        Task<IEnumerable<TaskResponseDto>> GetUserTasksAsync(int userId);

        Task<TaskResponseDto?> GetByIdAsync(int taskId, int userId);
        Task<bool> UpdateAsync(int taskId, int userId, UpdateTaskDto request);
    }
}
