using ConsultingCRM.API.Extensions;
using ConsultingCRM.Buisnes.Features.Task.ChangeTaskStatus;
using ConsultingCRM.Buisnes.Features.Task.CreateTask;
using ConsultingCRM.Buisnes.Features.Task.EditTask;
using ConsultingCRM.Buisnes.Features.Task.GetTaskById;
using ConsultingCRM.Buisnes.Features.Task.GetTasks;
using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultingCRM.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize]
    public class TasksController : Controller
    {
        private readonly IMediator _mediator;
        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создать задачу
        /// </summary>
        [HttpPost("")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> CreateTask(CreateTaskRequest request)
        {
            var command = new CreateTaskCommand(
                request.Title,
                request.Description,
                request.Priority,
                request.Deadline,
                request.AssigneeId,
                request.CreatorId,
                request.ProjectId);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => CreatedAtAction(
                    nameof(GetTaskById), 
                    new { id = responce.Result }, 
                    ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Изменить задачу
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> EditTask(Guid id, [FromBody] EditTaskRequest request)
        {
            var command = new EditTaskCommand(
                id,
                request.Title,
                request.Description,
                request.Priority,
                request.Deadline,
                request.AssigneeId);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить задачу по ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult> GetTaskById(Guid id)
        {
            var command = new GetTaskByIdQuery(id, HttpContext.GetUserRole(), HttpContext.GetUserId());
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить список задач (фильтрация)
        /// </summary>
        [HttpGet("")]
        [Authorize]
        public async Task<ActionResult> GetTasks([FromQuery] DtoTasksFilter? filter = null)
        {
            //Executor get only his tasks
            if (HttpContext.GetUserRole() == Core.Enums.RoleEnum.Executor)
            {
                if (filter != null)
                {
                    filter.AssigneeId = HttpContext.GetUserId();
                }
                else
                {
                    return Forbid("Access Denied");
                }
            }

            var command = new GetTasksQuery(filter);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Изменить статус задачи
        /// </summary>
        [HttpPatch("{id}/status")]
        [Authorize]
        public async Task<ActionResult> ChangeTaskStatus(Guid id, [FromBody] ChangeTaskStatusRequest request)
        {
            var command = new ChangeTaskStatusCommand(
                id, 
                request.Status, 
                request.BlockReason,
                HttpContext.GetUserRole(), 
                HttpContext.GetUserId());
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить задачи по проекту
        /// </summary>
        [HttpGet("~/api/projects/{projectId}/tasks")]
        [Authorize("AdminOrManager")]
        public async Task<ActionResult> GetTaskFromProject(Guid projectId)
        {
            var command = new GetTasksQuery(new DtoTasksFilter { ProjectId = projectId });
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить задачи пользователя
        /// </summary>
        [HttpGet("~/api/users/{userId}/tasks")]
        [Authorize]
        public async Task<ActionResult> GetTaskFromUser(Guid userId)
        {
            //Executor get only his tasks
            if (HttpContext.GetUserRole() == Core.Enums.RoleEnum.Executor)
            {
                if (HttpContext.GetUserId() != userId) return Forbid("Access Denied");
            }

            var command = new GetTasksQuery(new DtoTasksFilter { AssigneeId = userId });
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить просроченные задачи
        /// </summary>
        [HttpGet("overdue")]
        [Authorize("AdminOrManager")]
        public async Task<ActionResult> GetOverdueTask()
        {
            var command = new GetTasksQuery(new DtoTasksFilter { isOverdue = true });
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }
    }
}
