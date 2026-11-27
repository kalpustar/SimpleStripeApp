using System;

namespace SimpleStripeApp
{
    public partial class PaymentCancel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Nothing to do: the pending payment row remains 'Pending'.
            // The user can retry from Payment.aspx.
        }
    }
}
