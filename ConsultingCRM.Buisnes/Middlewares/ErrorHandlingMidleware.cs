using ConsultingCRM.Core.Results;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace ConsultingCRM.Buisnes.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            BuisnesException error;

            if (exception.GetType() == typeof(ValidationException))
            {
                var errorMessage = "ValidationException: " + ((ValidationException)exception).Errors.FirstOrDefault()?.ErrorMessage;
                error = new BuisnesException(StatusCodes.Status400BadRequest, errorMessage);
            }
            else
            {
                var errorMessage = exception.Message;
                error = new BuisnesException(StatusCodes.Status500InternalServerError, errorMessage);
            }

            //forming response
            context.Response.ContentType = "application/json";
            var apiResponce = ApiResponce<object>.FailedRequest(error);
            context.Response.StatusCode = apiResponce.Error!.statusCode;
            await context.Response.WriteAsync(JsonConvert.SerializeObject(apiResponce));
        }
    }
}
