using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using E_CommerceApi.Data;
using E_CommerceApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace E_CommerceApi.Authentication
{
    public class BasicAuthenticationHandller : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly AppDbContext _db;

        public BasicAuthenticationHandller(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, AppDbContext db) : base(options, logger, encoder)
        {
            _db = db;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(AuthenticateResult.NoResult());

            var auth = Request.Headers["Authorization"].ToString();
            if (!auth.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(AuthenticateResult.Fail("Invalid Scheme"));

            var encoded = auth["Basic ".Length..];
            var decoded = Convert.FromBase64String(encoded);
            var decodedstr = Encoding.UTF8.GetString(decoded);

            var usernameAndPassword = decodedstr.Split(':',2);

            var email = usernameAndPassword[0];
            var password = usernameAndPassword[1];


            var userFromDB = _db.Users.FirstOrDefault(u => u.Email == email);

            if(userFromDB == null)
                return Task.FromResult(AuthenticateResult.Fail("Invalid Email!!"));

            var hasher = new PasswordHasher<User>();

            var verify = hasher.VerifyHashedPassword(
                userFromDB,
                userFromDB.Password,
                password
            );

            if (verify != PasswordVerificationResult.Success)
                return Task.FromResult(AuthenticateResult.Fail("Invalid Password!"));
            
            var identity = new ClaimsIdentity(new Claim[]
            {
                 new Claim(ClaimTypes.NameIdentifier , userFromDB.Id.ToString()),
                 new Claim(ClaimTypes.Name , userFromDB.FirstName + " " + userFromDB.LastName)
            },"Basic");

            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principal, "Basic");

            return Task.FromResult(AuthenticateResult.Success(ticket));

        }
    }
}
