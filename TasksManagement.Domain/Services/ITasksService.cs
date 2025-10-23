using TasksManagement.Domain.Models;

namespace TasksManagement.Domain.Services
{
    public interface ITasksService
    {
        Task<Result<ManagedTask>> GetById(int id);
        Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus? status = null);
        Task<Result<ManagedTask>> Create(ManagedTask task);
    }
}
