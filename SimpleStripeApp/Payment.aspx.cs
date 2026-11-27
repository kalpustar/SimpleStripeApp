using System;
using System.Globalization;
using System.Web;

namespace SimpleStripeApp
{
    public partial class Payment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Access control: must be authenticated. (Also enforced in Web.config.)
            if (!AuthenticationHelper.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Already paid? No need to pay again - go to the dashboard.
            if (!IsPostBack)
            {
                int userId = AuthenticationHelper.CurrentUserId;
                try
                {
                    if (StripePaymentHelper.HasActivePayment(userId))
                    {
                        Response.Redirect("Dashboard.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }
                catch (Exception)
                {
                    // If the status check fails, let the user see the pay page.
                }

                BindSummary();
            }
        }

        private void BindSummary()
        {
            litProductName.Text = Server.HtmlEncode(StripePaymentHelper.ProductName);
            litCurrency.Text = Server.HtmlEncode(StripePaymentHelper.Currency.ToUpperInvariant());
            litAmount.Text = string.Format(
                "{0} {1}",
                StripePaymentHelper.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                StripePaymentHelper.Currency.ToUpperInvariant());
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            if (!AuthenticationHelper.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = AuthenticationHelper.CurrentUserId;
            string email = AuthenticationHelper.CurrentEmail;

            // Guard against paying twice.
            try
            {
                if (StripePaymentHelper.HasActivePayment(userId))
                {
                    Response.Redirect("Dashboard.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                CheckoutSession session = StripePaymentHelper.CreateCheckoutSession(userId, email);

                // Hand the browser over to Stripe's hosted checkout page.
                Response.Redirect(session.Url, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowError("We couldn't start the checkout session. " +
                          "Please verify the Stripe configuration and try again.");
                System.Diagnostics.Debug.WriteLine("Stripe checkout error: " + ex);
                BindSummary();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthenticationHelper.SignOut();
            Response.Redirect("Login.aspx");
        }

        private void ShowError(string message)
        {
            litMessage.Text = HttpUtility.HtmlEncode(message);
            pnlMessage.Visible = true;
        }
    }
}
