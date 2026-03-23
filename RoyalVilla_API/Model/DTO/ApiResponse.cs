namespace RoyalVilla_API.Model.DTO
{
    public class ApiResponse<TData>
    {
        public bool IsSuccess { get; set; } = true;
        public object? Result { get; set; }
        public string? Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public object? Errors { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public static ApiResponse<TData> Create(bool isSuccess, string? message, int statusCode, object? errors = null, object? result = default)
        {
            return new ApiResponse<TData>
            {
                IsSuccess = isSuccess,
                Result = result,
                Message = message,
                StatusCode = statusCode,
                Errors = errors
            };
        }

        public static ApiResponse<TData> Ok(TData result, string message) =>
            Create(true, message, 200, result:result);

        public static ApiResponse<TData> CreatedAt(TData result, string message) =>
            Create(true, message, 201, result:result);

        public static ApiResponse<TData> BadRequest(string? message, object? errors) =>
            Create(false, message, 400, errors);

        public static ApiResponse<TData> NotFound(string message) =>
            Create(false, message, 404);

        public static ApiResponse<TData> Conflict(string message) =>
            Create(false, message, 409);

        public static ApiResponse<TData> Error(string message, int statusCode, Object? errors = null) =>
            Create(false, message, statusCode, errors:errors);




    }
}
