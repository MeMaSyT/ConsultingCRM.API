using AutoMapper;
using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Entities;

namespace ConsultingCRM.Buisnes.Features.User
{
    public class MappingUser : Profile
    {
        public MappingUser()
        {
            CreateMap<UserEntity, GetUserResponce>();
        }
    }
}
