using CoreApp.Helper;
using CoreApp.Models;

namespace CoreApp.DTO
{
    public interface ISessionService
    {
        UserSession GetUserSession();
        string GetEmail();
        string GetFullName();
        string GetToken();
    }

    public class SessionService : ISessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public UserSession GetUserSession()
        {
            return SessionHelper.GetObjectFromJson<UserSession>(_httpContextAccessor.HttpContext.Session, "UserSession");
        }

        public string GetEmail()
        {
            return _httpContextAccessor.HttpContext.Session.GetString("Email");
        }

        public string GetFullName()
        {
            return _httpContextAccessor.HttpContext.Session.GetString("FullName");
        }

        public string GetToken()
        {
            return _httpContextAccessor.HttpContext.Session.GetString("Token");
        }
    }
}
