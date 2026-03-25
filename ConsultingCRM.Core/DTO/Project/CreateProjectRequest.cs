namespace ConsultingCRM.Core.DTO.Project
{
    public record CreateProjectRequest
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public string ClientName { get; init; }
        public DateTime Deadline { get; init; }

        public Guid CreatedBy { get; init; }
    };
}
