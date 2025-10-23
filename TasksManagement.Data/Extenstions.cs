using Microsoft.Extensions.DependencyInjection;
using TasksManagement.Domain.Data;
using TasksManagement.Domain.Interfaces;

namespace TasksManagement.Data
{
    public static class Extensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
            return services;
        }
    }
}
