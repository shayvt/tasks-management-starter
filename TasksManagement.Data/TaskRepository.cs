using System.Collections.Concurrent;
using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Domain.Data;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<int, ManagedTask> _storage = new();
    private int _id = 0;

    public Task<Result<ManagedTask>> Create(ManagedTask task)
    {
        var result = new Result<ManagedTask>();

        var id = Interlocked.Increment(ref _id);
        task.Id = id;

        if (!_storage.TryAdd(id, task))
        {
            result.ErrorCode = ErrorCode.Fail;
            result.ErrorDescription = "Failed to persist task.";
            return Task.FromResult(result);
        }

        result.Data = task;
        return Task.FromResult(result);
    }

    public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus? status)
    {
        var items = _storage.Values.AsEnumerable();

        if (status.HasValue)
            items = items.Where(t => t.Status == status.Value);

        return Task.FromResult(new Result<List<ManagedTask>>
        {
            Data = items.OrderBy(t => t.Id).ToList()
        });
    }

    public Task<Result<ManagedTask>> GetById(int id)
    {
        if (_storage.TryGetValue(id, out var task))
        {
            return Task.FromResult(new Result<ManagedTask> { Data = task });
        }

        return Task.FromResult(new Result<ManagedTask>
        {
            ErrorCode = ErrorCode.NotFound,
            ErrorDescription = $"Task {id} not found."
        });
    }
}
