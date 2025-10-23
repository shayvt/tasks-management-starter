namespace TasksManagement.Domain.Models;

//TODO: Implement enums

public enum ManagedTaskStatus
{
    Pending,
    InpProgress,
    Completed,
    Cancelled
}

public enum ErrorCode
{
    Success,
    Fail,
    NotFound = 1
}