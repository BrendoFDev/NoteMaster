using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Filter
{
    public class AuthenticateUserFilter(
        NoteMasterDbContext context, 
        HttpContextToken contextAcessor,
        TokenService tokenService) : IAsyncAuthorizationFilter
    {
        private readonly NoteMasterDbContext _dbcontext = context;
        private readonly TokenService _tokenService = tokenService;
        private readonly HttpContextToken _httpContext = contextAcessor;
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var token = _httpContext.GetToken();

            var userId = Guid.Parse(await _tokenService.GetClaims(token));

            var user = await _dbcontext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId) ??
                throw new UnauthorizedAccessException("Você não possui acesso a esse recurso");
        }
    }
}
