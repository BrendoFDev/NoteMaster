using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Features.Users.CreateUser;
using NoteMaster.API.Features.Users.GetMe;
using NoteMaster.API.Features.Users.GetUser;
using NoteMaster.API.Features.Users.Login;
using NoteMaster.API.Filter;

namespace NoteMaster.API.Features.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult<CreateUserResponse>(this);
        }

        [HttpGet("{id:guid}")]
        [AuthenticateUser]
        public async Task<IActionResult> GetById(Guid id)
        {

            var result = await _mediator.Send(new GetUserQuery(id));
            return result.ToActionResult<GetUserResponse>(this);

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {

            var result = await _mediator.Send(command);
            return result.ToActionResult<LoginResponse>(this);
        }

        [HttpGet("me")]
        [AuthenticateUser]
        public async Task<IActionResult> GetMe()
        {
            var result = await _mediator.Send(new GetMeQuery());
            return result.ToActionResult<GetMeResponse>(this);
        }
    }
}
