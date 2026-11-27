using System;
using System.Web;

namespace SimpleStripeApp
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && AuthenticationHelper.IsAuthenticated)
            {
                Response.Redirect("Payment.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            string fullName = (txtFullName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;

            int newUserId;
            try
            {
                newUserId = UserHelper.RegisterUser(fullName, email, password);
            }
            catch (Exception)
            {
                ShowMessage("Registration is unavailable right now. Please try again shortly.", false);
                return;
            }

            if (newUserId == -1)
            {
                ShowMessage("An account with that email already exists. Try signing in instead.", false);
                return;
            }

            // Sign the new user in and send them straight to payment.
            AppUser user = UserHelper.GetById(newUserId);
            if (user != null)
            {
                AuthenticationHelper.SignIn(user, false);
            }

            Response.Redirect("Payment.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowMessage(string message, bool success)
        {
            litMessage.Text = HttpUtility.HtmlEncode(message);
            pnlMessage.CssClass = success ? "alert alert-success py-2" : "alert alert-danger py-2";
            pnlMessage.Visible = true;
        }
    }
}
