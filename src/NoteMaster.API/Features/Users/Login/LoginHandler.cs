using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Users.Login
{
    public class LoginHandler(NoteMasterDbContext db, TokenService tokenService) : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly NoteMasterDbContext _db = db;
        private readonly TokenService _tokenService = tokenService;

        public async Task<Result<LoginResponse>> Handle(
            LoginCommand command,
            CancellationToken cancellationToken)
        {
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

            if (user is null || !BCrypt.Net.BCrypt.Verify(command.Password, user.PasswordHash))
                return Result<LoginResponse>.Failure(["E-mail ou senha inválidos."]);

            var token = _tokenService.Generate(user);
            var response = new LoginResponse(token, user.Name, user.Email);

            return Result<LoginResponse>.Success(response);
        }
    }
}
