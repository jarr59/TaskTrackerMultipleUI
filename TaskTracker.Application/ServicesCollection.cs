using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.Application.Features.CreateTask;

namespace TaskTracker.Application
{
    public static class ServicesCollection 
    {
        public static void AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<CreateTaskHandler>();
        }
    }
}
