using ConsultingCRM.Core.Results;

namespace ConsultingCRM.Core.DTO
{
    public record ErrorDto
    {
        public int statusCode { get; init; }
        public string message { get; init; }
        public string stacktrace { get; init; }

        public ErrorDto(BuisnesException e)
        {
            statusCode = e.statusCode;
            message = e.Message;
            stacktrace = e.stacktrace;
        }
    };
}
