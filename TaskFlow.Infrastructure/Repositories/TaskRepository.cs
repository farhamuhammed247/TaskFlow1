using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TaskFlow.Infrastructure.Repositories
{
    public class TaskRepository:ITaskRepository
    {
        private readonly TaskFlowDbContext _context;

        public TaskRepository(TaskFlowDbContext context)
        {
            _context = context;
        }

        // Create
        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
        }

        // Get all tasks for a specific user
        public async Task<IEnumerable<TaskItem>> GetUserTasksAsync(int userId)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.Category)
                .Where(t => t.Project.UserId == userId)
                .ToListAsync();
        }

        // Get one task by ID for a specific user
        public async Task<TaskItem?> GetByIdAsync(int taskId, int userId)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t =>
                    t.Id == taskId &&
                    t.Project.UserId == userId);
        }
        public Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            return Task.CompletedTask;
        }

        public async Task<Project?> GetProjectForUserAsync(int projectId, int userId)
        {
            return await _context.Projects
                .FirstOrDefaultAsync(p =>
                    p.Id == projectId &&
                    p.UserId == userId);
        }

        // Save changes
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
