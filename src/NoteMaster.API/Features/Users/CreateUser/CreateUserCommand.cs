using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Users.CreateUser
{
    public record CreateUserCommand(
        string Name,
        string Email,
        string Password,
        string Document  
    ) : IRequest<Result<CreateUserResponse>>;

    public record CreateUserResponse(
        Guid Id,
        string Name,
        string Email
    );
}
