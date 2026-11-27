using System;
using System.Globalization;

namespace SimpleStripeApp
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            litProductName.Text = Server.HtmlEncode(StripePaymentHelper.ProductName);
            litPrice.Text = StripePaymentHelper.Amount.ToString("0.00", CultureInfo.InvariantCulture);
            litCurrency.Text = Server.HtmlEncode(StripePaymentHelper.Currency.ToUpperInvariant());
            litYear.Text = DateTime.Now.Year.ToString();
        }
    }
}
