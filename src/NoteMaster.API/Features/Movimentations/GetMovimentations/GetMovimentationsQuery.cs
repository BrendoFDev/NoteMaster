using MediatR;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Entities;

namespace NoteMaster.API.Features.Movimentations.GetMovimentations
{
    public record GetMovimentationsQuery(string? Title, MovimentationType? Type) : IRequest<Result<List<GetMovimentationsResponse>>>;
    public record GetMovimentationsResponse(Guid Id, string Title, MovimentationType Type);
}
