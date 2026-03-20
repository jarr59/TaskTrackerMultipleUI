using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.Application.Persistence.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure
{
    public static class ServiceCollection
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TaskTrackerDbContext>(e =>
            {
                e.UseSqlServer(configuration.GetConnectionString("default"));
            });

            services.AddScoped<ITaskEntityRepo, TaskEntityRepo>();
            services.AddScoped<IRepoBase, RepoBase>();
        }
    }
}
