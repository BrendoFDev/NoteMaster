using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Users.GetMe
{
    public record GetMeQuery() : IRequest<Result<GetMeResponse>>;
    public record GetMeResponse(
        Guid Id,
        string Name,
        string Email
    );
}
