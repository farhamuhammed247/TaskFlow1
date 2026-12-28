
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskFlow.Infrastructure.Persistence
{
    public class TaskFlowDbContextFactory
        : IDesignTimeDbContextFactory<TaskFlowDbContext>
    {
        public TaskFlowDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<TaskFlowDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-EIFLNP4;Database=TaskFlowDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new TaskFlowDbContext(optionsBuilder.Options);
        }
    }
}
