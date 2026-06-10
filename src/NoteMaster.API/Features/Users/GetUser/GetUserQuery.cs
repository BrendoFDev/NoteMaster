using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Users.GetUser
{
    public record GetUserQuery(Guid Id) : IRequest<Result<GetUserResponse>>;

    public record GetUserResponse(
        Guid Id,
        string Name,
        string Email
    );
}
