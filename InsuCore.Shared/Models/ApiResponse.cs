namespace InsuCore.Shared.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; }
        public int? StatusCode { get; set; }  // Nullable status code

        public ApiResponse()
        {
        }

        public ApiResponse(bool success, string message, T data = default, int? statusCode = null)
        {
            Success = success;
            Message = message;
            Data = data;
            Errors = new List<string>();
            StatusCode = statusCode;
        }

        public ApiResponse(bool success, string message, List<string> errors, int? statusCode = null)
        {
            Success = success;
            Message = message;
            Errors = errors ?? new List<string>();
            StatusCode = statusCode;
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation Successful", int? statusCode = null)
        {
            return new ApiResponse<T>(true, message, data, statusCode);
        }

        public static ApiResponse<T> ErrorResponse(string message = "Ocorreu um erro interno. Por favor, contacte a equipa técnica para assistência.", List<string> errors = null, int? statusCode = null)
        {
            return new ApiResponse<T>(false, message, errors, statusCode);
        }
    }
}