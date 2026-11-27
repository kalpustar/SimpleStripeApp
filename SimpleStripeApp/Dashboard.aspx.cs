using System;
using System.Globalization;

namespace SimpleStripeApp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Access control #1: must be authenticated (also enforced in Web.config).
            if (!AuthenticationHelper.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (IsPostBack) return;

            int userId = AuthenticationHelper.CurrentUserId;

            // Access control #2: must have a verified, active payment.
            PaymentRecord payment = StripePaymentHelper.GetActivePaymentForUser(userId);
            if (payment == null)
            {
                Response.Redirect("Payment.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            AppUser user = UserHelper.GetById(userId);
            if (user == null)
            {
                AuthenticationHelper.SignOut();
                Response.Redirect("Login.aspx");
                return;
            }

            BindDashboard(user, payment);
        }

        private void BindDashboard(AppUser user, PaymentRecord payment)
        {
            litFullName.Text = Server.HtmlEncode(user.FullName);
            litName.Text = Server.HtmlEncode(user.FullName);
            litEmail.Text = Server.HtmlEncode(user.Email);
            litStatus.Text = Server.HtmlEncode(payment.PaymentStatus);

            litPlan.Text = Server.HtmlEncode(StripePaymentHelper.ProductName);
            litAmount.Text = string.Format("{0} {1}",
                payment.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                (payment.Currency ?? string.Empty).ToUpperInvariant());

            litPaidDate.Text = payment.PaidDate.HasValue
                ? payment.PaidDate.Value.ToString("dd MMM yyyy, HH:mm 'UTC'", CultureInfo.InvariantCulture)
                : "&mdash;";

            litTxnId.Text = string.IsNullOrEmpty(payment.PaymentIntentId)
                ? "&mdash;"
                : Server.HtmlEncode(payment.PaymentIntentId);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthenticationHelper.SignOut();
            Response.Redirect("Login.aspx");
        }
    }
}
