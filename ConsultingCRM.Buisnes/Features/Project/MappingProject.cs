using AutoMapper;
using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Entities;

namespace ConsultingCRM.Buisnes.Features.Project
{
    public class MappingProject : Profile
    {
        public MappingProject()
        {
            CreateMap<ProjectEntity, GetProjectResponce>();
        }
    }
}
