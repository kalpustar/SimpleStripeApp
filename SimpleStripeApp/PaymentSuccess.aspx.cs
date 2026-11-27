using System;

namespace SimpleStripeApp
{
    public partial class PaymentSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthenticationHelper.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (IsPostBack) return;

            int userId = AuthenticationHelper.CurrentUserId;
            string sessionId = Request.QueryString["session_id"];

            // If the user is already marked paid (e.g. the webhook arrived first),
            // just send them through.
            if (StripePaymentHelper.HasActivePayment(userId))
            {
                RedirectToDashboard();
                return;
            }

            if (string.IsNullOrEmpty(sessionId))
            {
                ShowPending("We didn't receive a payment reference. If you completed payment, "
                    + "it may take a moment to process.");
                return;
            }

            // Only accept a session that belongs to THIS user.
            PaymentRecord record = StripePaymentHelper.GetBySessionId(sessionId);
            if (record == null || record.UserId != userId)
            {
                ShowPending("This payment reference doesn't match your account.");
                return;
            }

            // NEVER trust the redirect alone - verify with Stripe server-side.
            CheckoutSessionStatus status;
            try
            {
                status = StripePaymentHelper.RetrieveSessionStatus(sessionId);
            }
            catch (Exception)
            {
                ShowPending("We couldn't verify your payment right now. "
                    + "If you were charged, your access will be granted automatically shortly.");
                return;
            }

            if (status != null && status.IsPaid)
            {
                // Idempotent: a duplicate (webhook already did it) is harmless.
                StripePaymentHelper.MarkPaid(sessionId, status.PaymentIntentId);
                RedirectToDashboard();
            }
            else
            {
                ShowPending("Your payment hasn't been confirmed yet. "
                    + "If you completed checkout, please wait a moment and refresh.");
            }
        }

        private void RedirectToDashboard()
        {
            pnlSuccess.Visible = true;
            pnlPending.Visible = false;
            // Brief confirmation, then redirect.
            litRedirectScript.Text =
                "<script>setTimeout(function(){ window.location = 'Dashboard.aspx'; }, 2500);</script>";
        }

        private void ShowPending(string message)
        {
            pnlPending.Visible = true;
            pnlSuccess.Visible = false;
            litPendingMessage.Text = Server.HtmlEncode(message);
        }
    }
}
