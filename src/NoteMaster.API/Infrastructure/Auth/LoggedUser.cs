using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Infrastructure.Entities;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Infrastructure.Auth
{
    public class LoggedUser(NoteMasterDbContext context, HttpContextToken contextAccessor)
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly HttpContextToken _contextAccessor = contextAccessor;
        public async Task<User> GetCurrentUser()
        {
            var token = _contextAccessor.GetToken();
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id.ToString() == token)??
                throw new UnauthorizedAccessException("Você não tem acesso a esse recurso");

            return user;
        }
    }
}
