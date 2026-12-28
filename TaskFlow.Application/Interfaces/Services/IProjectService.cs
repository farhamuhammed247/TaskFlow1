using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Services
{
    public interface IProjectService
    {
        Task<Project> CreateAsync(Project project);

        Task<IEnumerable<Project>> GetUserProjectsAsync(
            int userId);
    }
}
