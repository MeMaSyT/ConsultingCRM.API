using ConsultingCRM.Buisnes.Features.User.CreateUser;
using ConsultingCRM.Buisnes.Features.User.GetUserById;
using ConsultingCRM.Buisnes.Features.User.GetUsers;
using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultingCRM.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class UsersController : Controller
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создать пользователя (регистрация)
        /// </summary>
        [HttpPost("")]
        public async Task<ActionResult> CreateUser(CreateUserRequest request)
        {
            var command = new CreateUserCommand(
                request.FullName,
                request.Email,
                request.Password,
                request.Role);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        [HttpGet("")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> GetUsers()
        {
            var command = new GetUsersQuery();
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }

        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<ActionResult> GetUserById(Guid id)
        {
            var command = new GetUserByIdQuery(id);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }
    }
}
