// Result.cs
namespace TasksManagement.Domain.Models
{
    public class Result<TData> : Result
    {
        public TData? Data { get; set; }   // set
    }

    public class Result
    {
        public ErrorCode ErrorCode { get; set; } = ErrorCode.Success; // set
        public string ErrorDescription { get; set; } = "";
    }
}
