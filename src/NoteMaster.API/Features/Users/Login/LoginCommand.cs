using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Users.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;

    public record LoginResponse(string Token, string Name, string Email);
}
