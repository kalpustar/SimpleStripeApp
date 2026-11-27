using System;
using System.Web;
using System.Web.Security;

namespace SimpleStripeApp
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Already signed in? Route them to the right place immediately.
            if (!IsPostBack && AuthenticationHelper.IsAuthenticated)
            {
                RedirectAfterLogin(AuthenticationHelper.CurrentUserId);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            string email = (txtEmail.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;

            AppUser user;
            try
            {
                user = UserHelper.ValidateCredentials(email, password);
            }
            catch (Exception)
            {
                ShowError("We couldn't sign you in right now. Please try again shortly.");
                return;
            }

            if (user == null)
            {
                // Deliberately generic: do not reveal which field was wrong.
                ShowError("Invalid email or password.");
                return;
            }

            AuthenticationHelper.SignIn(user, chkRemember.Checked);
            RedirectAfterLogin(user.UserId);
        }

        /// <summary>
        /// Decides where a logged-in user goes:
        ///   - Paid + active  -> Dashboard
        ///   - Otherwise      -> Payment
        /// A ReturnUrl is honored only when the user is already paid.
        /// </summary>
        private void RedirectAfterLogin(int userId)
        {
            bool hasPaid;
            try
            {
                hasPaid = StripePaymentHelper.HasActivePayment(userId);
            }
            catch (Exception)
            {
                hasPaid = false;
            }

            if (!hasPaid)
            {
                Response.Redirect("Payment.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl))
            {
                Response.Redirect(returnUrl, false);
            }
            else
            {
                Response.Redirect("Dashboard.aspx", false);
            }
            Context.ApplicationInstance.CompleteRequest();
        }

        private static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            // Allow only app-relative URLs (prevents open-redirect).
            return (url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\')));
        }

        private void ShowError(string message)
        {
            litMessage.Text = HttpUtility.HtmlEncode(message);
            pnlMessage.Visible = true;
        }
    }
}
