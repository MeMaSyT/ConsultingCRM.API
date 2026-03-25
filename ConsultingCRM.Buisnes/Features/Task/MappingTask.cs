using AutoMapper;
using ConsultingCRM.Buisnes.Features.Task.EditTask;
using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Entities;

namespace ConsultingCRM.Buisnes.Features.Task
{
    public class MappingTask : Profile
    {
        public MappingTask()
        {
            CreateMap<EditTaskCommand, DtoEditTask>();
            CreateMap<TaskEntity, GetTaskResponce>();
        }
    }
}
