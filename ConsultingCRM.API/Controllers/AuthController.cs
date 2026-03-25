using ConsultingCRM.Buisnes.Features.Auth.LoginUser;
using ConsultingCRM.Core.DTO.Auth;
using ConsultingCRM.Core.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsultingCRM.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Вход в систему
        /// </summary>
        [HttpPost("/login")]
        public async Task<ActionResult> Login(LoginRequest request)
        {
            var command = new LoginUserCommand(request.Email, request.Password);
            var responce = await _mediator.Send(command);

            return responce.Decide(
                success: x => Ok(ApiResponce<object>.SuccessRequest(responce.Result!)),
                failure: e => StatusCode(responce.Error!.statusCode, ApiResponce<object>.FailedRequest(responce.Error)));
        }
    }
}
