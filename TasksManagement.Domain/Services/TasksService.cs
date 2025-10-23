
using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Domain.Services
{
    public class TasksService : ITasksService
    {
        private readonly ITaskRepository _repo;

        public TasksService(ITaskRepository repo)
        {
            _repo = repo;
        }

        public Task<Result<ManagedTask>> GetById(int id)
            => _repo.GetById(id);

        public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus? status = null)
            => _repo.Get(status);

        public async Task<Result<ManagedTask>> Create(ManagedTask task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                return new Result<ManagedTask>
                {
                    ErrorCode = ErrorCode.Fail,
                    ErrorDescription = "Title is required."
                };
            }

            if (!Enum.IsDefined(typeof(ManagedTaskStatus), task.Status))
                task.Status = ManagedTaskStatus.Pending;

            return await _repo.Create(task);
        }
    }
}
