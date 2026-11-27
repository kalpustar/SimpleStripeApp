using System;
using System.Web;
using System.Web.Security;

namespace SimpleStripeApp
{
    /// <summary>
    /// Wraps Forms Authentication. The authenticated user's email is stored as
    /// the ticket name; the UserId and full name ride along in the ticket's
    /// encrypted UserData field so protected pages can identify the user
    /// without a second database round-trip.
    /// </summary>
    public static class AuthenticationHelper
    {
        /// <summary>Issues a Forms Authentication cookie for the given user.</summary>
        public static void SignIn(AppUser user, bool rememberMe)
        {
            // UserData payload: "<userId>|<fullName>"
            string userData = user.UserId.ToString() + "|" + (user.FullName ?? string.Empty);

            var ticket = new FormsAuthenticationTicket(
                version: 1,
                name: user.Email,
                issueDate: DateTime.Now,
                expiration: DateTime.Now.AddMinutes(60),
                isPersistent: rememberMe,
                userData: userData,
                cookiePath: FormsAuthentication.FormsCookiePath);

            string encrypted = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted)
            {
                HttpOnly = true,
                Secure = HttpContext.Current.Request.IsSecureConnection
            };
            if (rememberMe) cookie.Expires = ticket.Expiration;

            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        /// <summary>Clears the authentication cookie.</summary>
        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }

        /// <summary>True when the current request carries a valid auth cookie.</summary>
        public static bool IsAuthenticated
        {
            get
            {
                HttpContext ctx = HttpContext.Current;
                return ctx != null && ctx.User != null &&
                       ctx.User.Identity != null && ctx.User.Identity.IsAuthenticated;
            }
        }

        /// <summary>The authenticated user's email, or null.</summary>
        public static string CurrentEmail
        {
            get { return IsAuthenticated ? HttpContext.Current.User.Identity.Name : null; }
        }

        /// <summary>
        /// The authenticated user's UserId parsed from the ticket, or 0 if not
        /// available.
        /// </summary>
        public static int CurrentUserId
        {
            get
            {
                FormsAuthenticationTicket ticket = GetTicket();
                if (ticket == null) return 0;
                string[] parts = (ticket.UserData ?? string.Empty).Split('|');
                int userId;
                return int.TryParse(parts[0], out userId) ? userId : 0;
            }
        }

        /// <summary>The authenticated user's full name from the ticket, or "".</summary>
        public static string CurrentFullName
        {
            get
            {
                FormsAuthenticationTicket ticket = GetTicket();
                if (ticket == null) return string.Empty;
                string[] parts = (ticket.UserData ?? string.Empty).Split(new[] { '|' }, 2);
                return parts.Length > 1 ? parts[1] : string.Empty;
            }
        }

        private static FormsAuthenticationTicket GetTicket()
        {
            if (!IsAuthenticated) return null;
            var identity = HttpContext.Current.User.Identity as FormsIdentity;
            return identity != null ? identity.Ticket : null;
        }
    }
}
