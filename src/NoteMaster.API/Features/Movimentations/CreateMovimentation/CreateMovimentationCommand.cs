using MediatR;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Entities;

namespace NoteMaster.API.Features.Movimentations.CreateMovimentation
{
    public record CreateMovimentationCommand(string Title, MovimentationType Type) : IRequest<Result<CreateMovimentationResponse>>;
    public record CreateMovimentationResponse(Guid Id, string Title, MovimentationType Type);
}
