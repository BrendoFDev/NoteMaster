using Microsoft.AspNetCore.Mvc;

namespace NoteMaster.API.Filter
{
    public class AuthenticateUser : TypeFilterAttribute
    {
        public AuthenticateUser() : base(typeof(AuthenticateUserFilter))
        {
        }
    }
}
