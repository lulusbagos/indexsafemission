using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace MyMine.Models
{
    public class SessionCheckMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionCheckMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity.IsAuthenticated)
            {
                var authTicket = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                if (authTicket?.Properties?.ExpiresUtc != null)
                {
                    // Check if the authentication ticket has expired
                    if (authTicket.Properties.ExpiresUtc.Value < DateTimeOffset.UtcNow)
                    {
                        // Session expired, perform logout
                        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        context.Response.Redirect("/Auth/Logout"); // Redirect to logout page
                        return; // Stop further processing
                    }
                }
            }

            await _next(context); // Continue to the next middleware
        }
    }
}
