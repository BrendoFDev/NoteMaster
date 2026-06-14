using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Movimentations.GetMovimentations
{
    public class GetMovimentationsHandler(NoteMasterDbContext context, LoggedUser loggedUser) : IRequestHandler<GetMovimentationsQuery, Result<List<GetMovimentationsResponse>>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly LoggedUser _loggedUser = loggedUser;
        public async Task<Result<List<GetMovimentationsResponse>>> Handle(GetMovimentationsQuery request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();
            var movimentations = await _context.Movimentations.Where(x => x.UserId == user.Id).ToListAsync(cancellationToken);

            var response = movimentations.Select(x => new GetMovimentationsResponse(x.Id, x.Title, x.Type)).ToList();
            return Result<List<GetMovimentationsResponse>>.Success(response);
        }
    }
}
