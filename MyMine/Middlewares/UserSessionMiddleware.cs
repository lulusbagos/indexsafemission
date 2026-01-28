using CoreApp.Helper;
using CoreApp.Models;

namespace MyMine.Middlewares
{
    public class UserSessionMiddleware
    {
        private readonly RequestDelegate _next;

        public UserSessionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Abaikan request ke Auth/Login & Auth/Logout
            var path = context.Request.Path.Value?.ToLower();

            // Biarkan Auth controller lewat (supaya tidak infinite loop redirect)
            if (path != null && path.StartsWith("/auth"))
            {
                await _next(context);
                return;
            }

            // Ambil cookies
            var userSession = CookieHelper.GetObject<UserSession>(context.Request, "UserSession");

            // Kalau null → redirect ke login
            if (userSession == null)
            {
                context.Response.Redirect("/Auth/Login");
                return;
            }

            // Kalau ada → lanjut
            await _next(context);
        }
    }
}
