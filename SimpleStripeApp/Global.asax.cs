using System;
using System.Net;
using System.Web;

namespace SimpleStripeApp
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Stripe's API requires TLS 1.2. On .NET Framework 4.5 the default
            // negotiated protocol can be older, so enable TLS 1.2 explicitly for
            // every outbound HTTPS call made by the application.
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }
    }
}
