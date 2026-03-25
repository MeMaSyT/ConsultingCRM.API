using ConsultingCRM.Core.DTO;

namespace ConsultingCRM.Core.Results
{
    public class ApiResponce<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public ErrorDto? Error { get; set; }

        public static ApiResponce<T> SuccessRequest(T data, string message = "Request completed")
        {
            return new ApiResponce<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Error = null
            };
        }
        public static ApiResponce<T> FailedRequest(BuisnesException exception)
        {
            return new ApiResponce<T>
            {
                Success = false,
                Message = "Request execution failed",
                Data = default,
                Error = new ErrorDto(exception)
            };
        }
    }
}
