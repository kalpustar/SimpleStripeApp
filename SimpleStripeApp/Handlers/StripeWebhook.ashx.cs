using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;

namespace SimpleStripeApp.Handlers
{
    /// <summary>
    /// Stripe webhook endpoint (POST only). Stripe calls this URL whenever an
    /// event occurs. We:
    ///   1. Read the EXACT raw request body (required for signature checking).
    ///   2. Verify the "Stripe-Signature" header against the webhook secret.
    ///   3. For "checkout.session.completed" (paid), mark the payment paid
    ///      idempotently so duplicate deliveries are harmless.
    ///
    /// Always returns 200 for events we accept (so Stripe stops retrying) and
    /// 400 only when signature verification fails.
    /// </summary>
    public class StripeWebhook : IHttpHandler
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            HttpRequest request = context.Request;
            HttpResponse response = context.Response;
            response.ContentType = "application/json";

            if (!string.Equals(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                response.StatusCode = 405; // Method Not Allowed
                response.Write("{\"error\":\"method_not_allowed\"}");
                return;
            }

            // 1. Read the raw body exactly as sent.
            string payload;
            request.InputStream.Position = 0;
            using (var reader = new StreamReader(request.InputStream, Encoding.UTF8))
            {
                payload = reader.ReadToEnd();
            }

            string signature = request.Headers["Stripe-Signature"];

            // 2. Verify the signature.
            Dictionary<string, object> stripeEvent;
            try
            {
                stripeEvent = StripePaymentHelper.ConstructVerifiedEvent(payload, signature);
            }
            catch (Exception ex)
            {
                // Signature failure or malformed payload -> reject.
                response.StatusCode = 400;
                response.Write("{\"error\":\"invalid_signature\"}");
                System.Diagnostics.Debug.WriteLine("Webhook rejected: " + ex.Message);
                return;
            }

            // 3. Dispatch on event type.
            string eventType = GetString(stripeEvent, "type");
            try
            {
                switch (eventType)
                {
                    case "checkout.session.completed":
                    case "checkout.session.async_payment_succeeded":
                        HandleCheckoutCompleted(stripeEvent);
                        break;

                    case "checkout.session.expired":
                    case "checkout.session.async_payment_failed":
                        HandleCheckoutFailed(stripeEvent);
                        break;

                    // Other event types are acknowledged but ignored.
                }
            }
            catch (Exception ex)
            {
                // Log but still 200 so Stripe doesn't hammer retries for a
                // transient DB hiccup we can reconcile via the success page.
                System.Diagnostics.Debug.WriteLine("Webhook processing error: " + ex);
            }

            response.StatusCode = 200;
            response.Write("{\"received\":true}");
        }

        private static void HandleCheckoutCompleted(Dictionary<string, object> stripeEvent)
        {
            Dictionary<string, object> session = GetEventObject(stripeEvent);
            if (session == null) return;

            string sessionId = GetString(session, "id");
            string paymentStatus = GetString(session, "payment_status"); // "paid"
            string paymentIntentId = GetString(session, "payment_intent");

            if (string.IsNullOrEmpty(sessionId)) return;

            // Only mark paid when Stripe says the session is actually paid.
            if (string.Equals(paymentStatus, "paid", StringComparison.OrdinalIgnoreCase))
            {
                // Idempotent: duplicate webhook deliveries won't double-process.
                StripePaymentHelper.MarkPaid(sessionId, paymentIntentId);
            }
        }

        private static void HandleCheckoutFailed(Dictionary<string, object> stripeEvent)
        {
            Dictionary<string, object> session = GetEventObject(stripeEvent);
            if (session == null) return;

            string sessionId = GetString(session, "id");
            if (!string.IsNullOrEmpty(sessionId))
            {
                StripePaymentHelper.MarkFailed(sessionId);
            }
        }

        /// <summary>Returns event.data.object as a dictionary, or null.</summary>
        private static Dictionary<string, object> GetEventObject(Dictionary<string, object> stripeEvent)
        {
            object dataObj;
            if (stripeEvent == null || !stripeEvent.TryGetValue("data", out dataObj)) return null;
            var data = dataObj as Dictionary<string, object>;
            if (data == null) return null;

            object obj;
            if (!data.TryGetValue("object", out obj)) return null;
            return obj as Dictionary<string, object>;
        }

        private static string GetString(Dictionary<string, object> dict, string key)
        {
            object value;
            if (dict != null && dict.TryGetValue(key, out value) && value != null)
            {
                return value.ToString();
            }
            return null;
        }
    }
}
