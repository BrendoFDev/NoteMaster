using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Features.HelpCodes.Enum;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Movimentations.DeleteMovimentation
{
    public class DeleteMovimentationHandler(NoteMasterDbContext context, LoggedUser loggedUser) : IRequestHandler<DeleteMovimentationQuery, Result>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly LoggedUser _loggedUser = loggedUser;
        public async Task<Result> Handle(DeleteMovimentationQuery request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var movimentationExists = await _context.Movimentations.AnyAsync(x => x.Id == request.Id && x.UserId == user.Id, cancellationToken);
            if (!movimentationExists)
                return Result.Failure(["Movimentação não encontrada ou não existe"], ResultType.NotFound);

            await _context.Movimentations.Where(x => x.Id == request.Id && x.UserId == user.Id).ExecuteDeleteAsync(cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
