namespace NoteMaster.API.Infrastructure.Auth
{
    public class HttpContextToken(IHttpContextAccessor httpContext)
    {
        private readonly IHttpContextAccessor _httpContext = httpContext;

        public string GetToken()
        {
            var authorizationHeader = _httpContext.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
                throw new UnauthorizedAccessException("Token de autenticação não fornecido.");
            
            return authorizationHeader["Bearer ".Length..].Trim();
        }
    }
}
