using ConsultingCRM.API.Extensions;
using ConsultingCRM.Buisnes.Features.Project.ChangeProjectStatus;
using ConsultingCRM.Buisnes.Features.Project.CreateProject;
using ConsultingCRM.Buisnes.Features.Project.GetProjectById;
using ConsultingCRM.Buisnes.Features.Project.GetProjects;
using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultingCRM.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IMediator _mediator;
        public ProjectsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создать проект
        /// </summary>
        [HttpPost("")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> CreateProject(CreateProjectRequest request)
        {
            var command = new CreateProjectCommand(
                request.Name, 
                request.Description, 
                request.ClientName, 
                request.Deadline, 
                request.CreatedBy);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => CreatedAtAction(nameof(GetProjectById), new { id = responce.Result }, ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить проекты
        /// </summary>
        [HttpGet("")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> GetProjects()
        {
            var command = new GetProjectsQuery();
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить проект по ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> GetProjectById(Guid id)
        {
            var command = new GetProjectByIdQuery(id);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Изменить статус проекта
        /// </summary>
        [HttpPatch("{id}/status")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> ChangeProjectStatus(Guid id, ChangeProjectStatusRequest request)
        {
            var command = new ChangeProjectStatusCommand(id, request.Status, HttpContext.GetUserRole());
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }
    }
}
