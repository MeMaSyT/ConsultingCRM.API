using AutoMapper;
using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.EditTask
{
    public class EditTaskCommandHandler : IRequestHandler<EditTaskCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;
        private readonly IMapper _mapper;

        public EditTaskCommandHandler(ITasksRepository tasksRepository, IMapper mapper)
        {
            _tasksRepository = tasksRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(EditTaskCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var dto = _mapper.Map<DtoEditTask>(request);
            
            var dbResponce = await _tasksRepository.EditTask(dto);

            if (!dbResponce.IsSuccess) result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
            else result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
