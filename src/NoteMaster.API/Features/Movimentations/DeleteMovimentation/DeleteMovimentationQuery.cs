using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Movimentations.DeleteMovimentation
{
    public record DeleteMovimentationQuery(Guid Id) : IRequest<Result>;
}
