using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Users.GetMe
{
    public class GetMeHandler(LoggedUser loggedUser, NoteMasterDbContext context) : IRequestHandler<GetMeQuery, Result<GetMeResponse>>
    {
        private readonly LoggedUser _loggedUser = loggedUser;
        private readonly NoteMasterDbContext _context = context;
        public async Task<Result<GetMeResponse>> Handle(
            GetMeQuery query,
            CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var userData = await _context.Users.FirstAsync(x=> x.Id == user.Id, cancellationToken);

            var response = new GetMeResponse(
                userData.Id,
                userData.Name,
                userData.Email
            );

            return Result<GetMeResponse>.Success(response);
        }
    }
}
