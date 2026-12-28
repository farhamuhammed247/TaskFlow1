using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class ProjectService:IProjectService
    {
        private readonly IProjectRepository _repository;

        public ProjectService(IProjectRepository repository)
        {
            _repository = repository;
        }

        public async Task<Project> CreateAsync(Project project)
        {
            await _repository.AddAsync(project);
            await _repository.SaveChangesAsync();

            return project;
        }

        public async Task<IEnumerable<Project>> GetUserProjectsAsync(
            int userId)
        {
            return await _repository.GetUserProjectsAsync(userId);
        }

        public async Task<Project?> GetProjectForUserAsync(
            int projectId,
            int userId)
        {
            var project = await _repository.GetByIdAsync(projectId);

            if (project == null)
                return null;

            if (project.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You are not allowed to access this project.");

            return project;
        }
    }
}
