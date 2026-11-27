using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace SimpleStripeApp
{
    /// <summary>Plain data object representing a row in dbo.Payments.</summary>
    public class PaymentRecord
    {
        public int PaymentId { get; set; }
        public int UserId { get; set; }
        public string StripeSessionId { get; set; }
        public string PaymentIntentId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? PaidDate { get; set; }

        public bool IsPaid
        {
            get { return string.Equals(PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase); }
        }
    }

    /// <summary>
    /// Stripe Checkout integration implemented against the Stripe REST API
    /// directly (no external SDK). This keeps the project compatible with
    /// .NET Framework 4.5, which the current Stripe.NET NuGet package no
    /// longer supports.
    ///
    /// Responsibilities:
    ///   - Create a Checkout Session server-side (secret key never leaves server).
    ///   - Retrieve a Checkout Session to verify payment status server-side.
    ///   - Verify webhook signatures (HMAC-SHA256).
    ///   - Persist payment rows and mark them paid idempotently.
    /// </summary>
    public static class StripePaymentHelper
    {
        private const string StripeApiBase = "https://api.stripe.com/v1";

        // ---------------------------------------------------------------
        // Configuration accessors
        // ---------------------------------------------------------------
        public static string SecretKey
        {
            get { return RequireSetting("Stripe:SecretKey"); }
        }

        public static string PublishableKey
        {
            get { return ConfigurationManager.AppSettings["Stripe:PublishableKey"] ?? string.Empty; }
        }

        public static string WebhookSecret
        {
            get { return RequireSetting("Stripe:WebhookSecret"); }
        }

        public static string ProductName
        {
            get { return ConfigurationManager.AppSettings["App:ProductName"] ?? "Subscription"; }
        }

        public static string Currency
        {
            get { return (ConfigurationManager.AppSettings["App:Currency"] ?? "usd").ToLowerInvariant(); }
        }

        /// <summary>Configured amount in major units (e.g. 19.99).</summary>
        public static decimal Amount
        {
            get
            {
                decimal amount;
                string raw = ConfigurationManager.AppSettings["App:Amount"] ?? "0";
                return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)
                    ? amount : 0m;
            }
        }

        public static string BaseUrl
        {
            get { return (ConfigurationManager.AppSettings["App:BaseUrl"] ?? string.Empty).TrimEnd('/'); }
        }

        private static string RequireSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrEmpty(value) || value.IndexOf("REPLACE", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                throw new ConfigurationErrorsException(
                    "App setting '" + key + "' is not configured in Web.config.");
            }
            return value;
        }

        /// <summary>Converts major currency units to the integer minor unit Stripe expects.</summary>
        private static long ToMinorUnits(decimal amount)
        {
            // Covers zero-decimal currencies would need special handling; usd/eur/etc. use 2 decimals.
            return (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        }

        // ---------------------------------------------------------------
        // Stripe REST calls
        // ---------------------------------------------------------------

        /// <summary>
        /// Creates a Stripe Checkout Session for the given user and returns the
        /// (sessionId, checkoutUrl). A matching pending row is written to the
        /// database before returning.
        /// </summary>
        public static CheckoutSession CreateCheckoutSession(int userId, string customerEmail)
        {
            string successUrl = BaseUrl + "/PaymentSuccess.aspx?session_id={CHECKOUT_SESSION_ID}";
            string cancelUrl = BaseUrl + "/PaymentCancel.aspx";

            var form = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("mode", "payment"),
                new KeyValuePair<string, string>("success_url", successUrl),
                new KeyValuePair<string, string>("cancel_url", cancelUrl),
                new KeyValuePair<string, string>("client_reference_id", userId.ToString()),
                new KeyValuePair<string, string>("customer_email", customerEmail ?? string.Empty),
                new KeyValuePair<string, string>("line_items[0][quantity]", "1"),
                new KeyValuePair<string, string>("line_items[0][price_data][currency]", Currency),
                new KeyValuePair<string, string>("line_items[0][price_data][unit_amount]", ToMinorUnits(Amount).ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<string, string>("line_items[0][price_data][product_data][name]", ProductName),
            };

            Dictionary<string, object> json = PostForm(StripeApiBase + "/checkout/sessions", form);

            string sessionId = GetString(json, "id");
            string url = GetString(json, "url");

            if (string.IsNullOrEmpty(sessionId) || string.IsNullOrEmpty(url))
            {
                throw new InvalidOperationException("Stripe did not return a valid Checkout Session.");
            }

            // Record a pending payment tied to this session.
            CreatePendingPayment(userId, sessionId, Amount, Currency);

            return new CheckoutSession { Id = sessionId, Url = url };
        }

        /// <summary>
        /// Retrieves a Checkout Session from Stripe and returns its verified
        /// status details. Used by the success page to confirm payment
        /// server-side (never trust the redirect alone).
        /// </summary>
        public static CheckoutSessionStatus RetrieveSessionStatus(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return null;

            Dictionary<string, object> json = Get(StripeApiBase + "/checkout/sessions/" +
                Uri.EscapeDataString(sessionId));

            return new CheckoutSessionStatus
            {
                SessionId = GetString(json, "id"),
                PaymentStatus = GetString(json, "payment_status"), // paid | unpaid | no_payment_required
                Status = GetString(json, "status"),                 // complete | open | expired
                PaymentIntentId = GetString(json, "payment_intent"),
                ClientReferenceId = GetString(json, "client_reference_id")
            };
        }

        private static Dictionary<string, object> PostForm(string url, List<KeyValuePair<string, string>> form)
        {
            var sb = new StringBuilder();
            foreach (var kv in form)
            {
                if (sb.Length > 0) sb.Append('&');
                sb.Append(Uri.EscapeDataString(kv.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(kv.Value ?? string.Empty));
            }
            byte[] body = Encoding.UTF8.GetBytes(sb.ToString());

            HttpWebRequest request = BuildRequest(url, "POST");
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = body.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(body, 0, body.Length);
            }

            return ReadResponse(request);
        }

        private static Dictionary<string, object> Get(string url)
        {
            HttpWebRequest request = BuildRequest(url, "GET");
            return ReadResponse(request);
        }

        private static HttpWebRequest BuildRequest(string url, string method)
        {
            // Stripe requires TLS 1.2 (also set globally in Global.asax).
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method;
            request.Accept = "application/json";

            // HTTP Basic auth: secret key as username, empty password.
            string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes(SecretKey + ":"));
            request.Headers[HttpRequestHeader.Authorization] = "Basic " + auth;
            request.UserAgent = "SimpleStripeApp/1.0 (.NET Framework 4.5)";
            return request;
        }

        private static Dictionary<string, object> ReadResponse(HttpWebRequest request)
        {
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    return Deserialize(reader.ReadToEnd());
                }
            }
            catch (WebException ex)
            {
                string detail = "Stripe API request failed.";
                if (ex.Response != null)
                {
                    using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        detail = "Stripe API error: " + reader.ReadToEnd();
                    }
                }
                throw new InvalidOperationException(detail, ex);
            }
        }

        private static Dictionary<string, object> Deserialize(string jsonText)
        {
            var serializer = new JavaScriptSerializer();
            return serializer.Deserialize<Dictionary<string, object>>(jsonText)
                   ?? new Dictionary<string, object>();
        }

        private static string GetString(Dictionary<string, object> json, string key)
        {
            object value;
            if (json != null && json.TryGetValue(key, out value) && value != null)
            {
                return value.ToString();
            }
            return null;
        }

        // ---------------------------------------------------------------
        // Webhook signature verification
        // ---------------------------------------------------------------

        /// <summary>
        /// Verifies a Stripe webhook signature and, on success, returns the
        /// parsed event. Throws on any verification failure.
        /// </summary>
        /// <param name="payload">The exact raw request body bytes, decoded as UTF-8.</param>
        /// <param name="signatureHeader">The value of the "Stripe-Signature" header.</param>
        /// <param name="toleranceSeconds">Max allowed age of the timestamp.</param>
        public static Dictionary<string, object> ConstructVerifiedEvent(
            string payload, string signatureHeader, int toleranceSeconds = 300)
        {
            if (string.IsNullOrEmpty(signatureHeader))
                throw new InvalidOperationException("Missing Stripe-Signature header.");

            string timestamp = null;
            var signatures = new List<string>();
            foreach (string part in signatureHeader.Split(','))
            {
                int eq = part.IndexOf('=');
                if (eq <= 0) continue;
                string k = part.Substring(0, eq).Trim();
                string v = part.Substring(eq + 1).Trim();
                if (k == "t") timestamp = v;
                else if (k == "v1") signatures.Add(v);
            }

            if (timestamp == null || signatures.Count == 0)
                throw new InvalidOperationException("Malformed Stripe-Signature header.");

            // Optional replay protection.
            long ts;
            if (long.TryParse(timestamp, out ts) && toleranceSeconds > 0)
            {
                // Unix epoch computed manually (DateTimeOffset.ToUnixTimeSeconds
                // is only available on .NET Framework 4.6+).
                var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                long now = (long)(DateTime.UtcNow - epoch).TotalSeconds;
                if (Math.Abs(now - ts) > toleranceSeconds)
                    throw new InvalidOperationException("Webhook timestamp outside tolerance.");
            }

            string signedPayload = timestamp + "." + payload;
            string expected = ComputeHmacSha256Hex(WebhookSecret, signedPayload);

            bool match = false;
            foreach (string candidate in signatures)
            {
                if (FixedTimeEquals(candidate, expected)) { match = true; break; }
            }
            if (!match)
                throw new InvalidOperationException("Webhook signature verification failed.");

            return Deserialize(payload);
        }

        private static string ComputeHmacSha256Hex(string key, string message)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // ---------------------------------------------------------------
        // Payment persistence (stored procedures)
        // ---------------------------------------------------------------

        public static int CreatePendingPayment(int userId, string sessionId, decimal amount, string currency)
        {
            object result = DatabaseHelper.ExecuteScalar("dbo.Payments_CreatePending",
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
                new SqlParameter("@StripeSessionId", SqlDbType.NVarChar, 255) { Value = sessionId },
                new SqlParameter("@Amount", SqlDbType.Decimal) { Value = amount, Precision = 18, Scale = 2 },
                new SqlParameter("@Currency", SqlDbType.NVarChar, 10) { Value = currency });

            return Convert.ToInt32(result);
        }

        public static PaymentRecord GetBySessionId(string sessionId)
        {
            DataTable table = DatabaseHelper.ExecuteDataTable("dbo.Payments_GetBySessionId",
                new SqlParameter("@StripeSessionId", SqlDbType.NVarChar, 255) { Value = sessionId });
            return table.Rows.Count == 0 ? null : MapPayment(table.Rows[0]);
        }

        public static PaymentRecord GetActivePaymentForUser(int userId)
        {
            DataTable table = DatabaseHelper.ExecuteDataTable("dbo.Payments_GetActiveByUserId",
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
            return table.Rows.Count == 0 ? null : MapPayment(table.Rows[0]);
        }

        /// <summary>Returns true if the user currently has an active paid payment.</summary>
        public static bool HasActivePayment(int userId)
        {
            return GetActivePaymentForUser(userId) != null;
        }

        /// <summary>
        /// Idempotently marks a payment paid. Returns true only if THIS call
        /// performed the transition (rows affected == 1); duplicate webhook
        /// deliveries return false and change nothing.
        /// </summary>
        public static bool MarkPaid(string sessionId, string paymentIntentId)
        {
            object result = DatabaseHelper.ExecuteScalar("dbo.Payments_MarkPaid",
                new SqlParameter("@StripeSessionId", SqlDbType.NVarChar, 255) { Value = sessionId },
                new SqlParameter("@PaymentIntentId", SqlDbType.NVarChar, 255)
                    { Value = (object)paymentIntentId ?? DBNull.Value });

            return Convert.ToInt32(result) == 1;
        }

        public static void MarkFailed(string sessionId)
        {
            DatabaseHelper.ExecuteScalar("dbo.Payments_MarkFailed",
                new SqlParameter("@StripeSessionId", SqlDbType.NVarChar, 255) { Value = sessionId });
        }

        private static PaymentRecord MapPayment(DataRow row)
        {
            return new PaymentRecord
            {
                PaymentId = Convert.ToInt32(row["PaymentId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                StripeSessionId = row["StripeSessionId"] == DBNull.Value ? null : Convert.ToString(row["StripeSessionId"]),
                PaymentIntentId = row["PaymentIntentId"] == DBNull.Value ? null : Convert.ToString(row["PaymentIntentId"]),
                Amount = Convert.ToDecimal(row["Amount"]),
                Currency = Convert.ToString(row["Currency"]),
                PaymentStatus = Convert.ToString(row["PaymentStatus"]),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                PaidDate = row["PaidDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["PaidDate"])
            };
        }
    }

    public class CheckoutSession
    {
        public string Id { get; set; }
        public string Url { get; set; }
    }

    public class CheckoutSessionStatus
    {
        public string SessionId { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string PaymentIntentId { get; set; }
        public string ClientReferenceId { get; set; }

        public bool IsPaid
        {
            get { return string.Equals(PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase); }
        }
    }
}
