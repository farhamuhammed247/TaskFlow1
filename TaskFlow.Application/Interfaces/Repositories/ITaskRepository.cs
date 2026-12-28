using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);

        // Get all tasks for a specific user
        Task<IEnumerable<TaskItem>> GetUserTasksAsync(int userId);

        // Get one task by ID for a specific user
        Task<TaskItem?> GetByIdAsync(int taskId, int userId);

        Task<Project?> GetProjectForUserAsync(int projectId, int userId);
        Task UpdateAsync(TaskItem task);
        // Save changes
        Task SaveChangesAsync();
    }
}
