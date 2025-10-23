using Microsoft.AspNetCore.Mvc;
using TasksManagement.Domain.Models;
using TasksManagement.Domain.Services;

namespace TasksManagement.Web;

public static class EndpointExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        // GET /api/tasks?status=...
        app.MapGet("/api/tasks", async (
            [FromServices] ITasksService svc,
            [FromQuery] ManagedTaskStatus? status) =>
        {
            var res = await svc.Get(status);
            return ToHttpResult(res);
        })
        .WithName("GetTasks");

        // GET /api/tasks/{id}
        app.MapGet("/api/tasks/{id:int}", async (
            [FromServices] ITasksService svc,
            int id) =>
        {
            var res = await svc.GetById(id);
            return ToHttpResult(res);
        })
        .WithName("GetTaskById");

        // POST /api/tasks
        app.MapPost("/api/tasks", async (
            [FromServices] ITasksService svc,
            [FromBody] CreateTaskDto dto) =>
        {
            var task = new ManagedTask
            {
                Title = dto.Title,
                Description = dto.Description ?? "",
                Status = dto.Status ?? ManagedTaskStatus.Pending
            };

            var res = await svc.Create(task);
            if (res.ErrorCode == ErrorCode.Success && res.Data is not null)
                return Results.Created($"/api/tasks/{res.Data.Id}", res.Data);

            return ToHttpResult(res);
        })
        .WithName("CreateTask");

        return app;
    }

    private static IResult ToHttpResult<T>(Result<T> result)
    {
        return result.ErrorCode switch
        {
            ErrorCode.Success => Results.Ok(result.Data),
            ErrorCode.NotFound => Results.NotFound(new { error = result.ErrorDescription }),
            _ => Results.BadRequest(new { error = result.ErrorDescription })
        };
    }

    private record CreateTaskDto(string Title, string? Description, ManagedTaskStatus? Status);
}
