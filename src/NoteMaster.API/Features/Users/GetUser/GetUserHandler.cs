using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Users.GetUser
{
    public class GetUserHandler(NoteMasterDbContext db) : IRequestHandler<GetUserQuery, Result<GetUserResponse>>
    {
        private readonly NoteMasterDbContext _db = db;

        public async Task<Result<GetUserResponse>> Handle(
            GetUserQuery query,
            CancellationToken cancellationToken)
        {
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == query.Id, cancellationToken);

            if (user is null)
                return Result<GetUserResponse>.Failure(["Usuário não existe ou não foi encontrado"], HelpCodes.Enum.ResultType.BadRequest);

            var response  =new GetUserResponse(
                user.Id,
                user.Name,
                user.Email
            );

            return Result<GetUserResponse>.Success(response);
        }
    }
}
