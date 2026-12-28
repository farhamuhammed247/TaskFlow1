using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(int id);

        Task<IEnumerable<Project>> GetUserProjectsAsync(int userId);

        // Get a project only if it belongs to the user
        Task<Project?> GetProjectForUserAsync(
            int projectId,
            int userId);

        Task AddAsync(Project project);

        Task SaveChangesAsync();
    }
}
