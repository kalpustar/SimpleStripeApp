# SimpleStripeApp

A small, complete **ASP.NET Web Forms** application (**.NET Framework 4.5**, C#, ADO.NET,
Forms Authentication, MSSQL) with **Stripe Checkout** payment integration.

Users register / log in, complete a one-time Stripe payment if they haven't paid,
and then reach a protected dashboard. On later logins, paid users go straight to
the dashboard.

---

## 1. Technology & design decisions

| Area | Choice |
|------|--------|
| Backend | ASP.NET **Web Forms** (`.aspx` / `.aspx.cs` / `.aspx.designer.cs`) |
| Framework | **.NET Framework 4.5** |
| Data access | **ADO.NET** + stored procedures (no Entity Framework) |
| Auth | **Forms Authentication**, PBKDF2 salted password hashing |
| Payments | **Stripe Checkout** (hosted) + **Stripe webhooks** |
| Stripe client | **Direct Stripe REST API calls** (see note below) |
| UI | Bootstrap 5 (vendored locally in `lib/bootstrap/`) + a small `site.css` |

> **Why REST instead of the Stripe.NET NuGet SDK?**
> The current Stripe.NET package targets .NET Framework **4.6.1+** / .NET Standard 2.0
> and will **not** install on .NET Framework 4.5. To keep the project fully
> compatible and dependency-free, Stripe is called directly over its REST API
> (`HttpWebRequest`) and **webhook signatures are verified manually with
> HMAC-SHA256** — exactly what the SDK does internally. No NuGet packages are
> required; the solution compiles as-is.

---

## 2. Project structure

```
SimpleStripeApp.sln
SimpleStripeApp/
├─ Default.aspx            (+ .cs / .designer.cs)   Home / landing + pricing
├─ Login.aspx             (+ .cs / .designer.cs)   Login
├─ Register.aspx          (+ .cs / .designer.cs)   Registration
├─ Payment.aspx          (+ .cs / .designer.cs)   Stripe Checkout entry
├─ PaymentSuccess.aspx    (+ .cs / .designer.cs)   Server-side payment verification
├─ PaymentCancel.aspx     (+ .cs / .designer.cs)   Cancelled payment
├─ Dashboard.aspx         (+ .cs / .designer.cs)   Protected dashboard
├─ Global.asax            (+ .cs)                  Enables TLS 1.2 for Stripe
├─ Web.config                                      Config, keys, auth, authorization
├─ App_Code/
│  ├─ DatabaseHelper.cs                            ADO.NET helpers
│  ├─ UserHelper.cs                                User registration / lookup
│  ├─ PasswordHelper.cs                            PBKDF2 salted hashing
│  ├─ AuthenticationHelper.cs                      Forms auth wrapper
│  └─ StripePaymentHelper.cs                       Stripe REST + webhook verify + payment DB
├─ Handlers/
│  └─ StripeWebhook.ashx   (+ .ashx.cs)            Webhook endpoint
├─ Styles/site.css
├─ Scripts/site.js
├─ Images/
└─ Database/
   ├─ CreateDatabase.sql                           DB + tables + indexes + FKs
   └─ StoredProcedures.sql                         All stored procedures
```

---

## 3. Prerequisites

- Windows with **Visual Studio 2019/2022** (workload: *ASP.NET and web development*).
- **.NET Framework 4.5** targeting pack (install via the VS Installer → Individual
  components, if a compile error says 4.5 is missing).
- **SQL Server** (Express/Developer/LocalDB) + **SSMS** or Azure Data Studio.
- A free **Stripe account** (test mode).

---

## 4. Database setup

1. Open **`Database/CreateDatabase.sql`** in SSMS, connect to your server, press
   **Execute**. This creates the `SimpleStripeApp` database, the `Users` and
   `Payments` tables, indexes, the unique email constraint, and the foreign key.
2. Open **`Database/StoredProcedures.sql`** and **Execute** it to create all
   stored procedures.

---

## 5. Configure connection string & Stripe keys

Everything is configured in **`SimpleStripeApp/Web.config`**.

### 5.1 Connection string
```xml
<connectionStrings>
  <add name="SimpleStripeApp"
       connectionString="Server=.\SQLEXPRESS;Database=SimpleStripeApp;Integrated Security=True;MultipleActiveResultSets=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```
- **Windows auth:** use the line above (change `Server=` to your instance).
- **SQL auth:** use the commented alternative with `User Id=` / `Password=`.

### 5.2 Stripe keys (Test Mode)
In the **Stripe Dashboard** (toggle **Test mode** ON):

1. **Developers → API keys** → copy the **Secret key** (`sk_test_…`) and
   **Publishable key** (`pk_test_…`).
2. Paste them into `Web.config`:
```xml
<add key="Stripe:SecretKey"      value="sk_test_xxxxxxxx" />
<add key="Stripe:PublishableKey" value="pk_test_xxxxxxxx" />
```
3. Set the product / price (minor units handled automatically):
```xml
<add key="App:ProductName" value="SimpleStripeApp Pro Subscription" />
<add key="App:Amount"      value="19.99" />
<add key="App:Currency"    value="usd" />
```
4. Set the app's public base URL (used to build Stripe success/cancel URLs).
   For IIS Express HTTPS this is typically:
```xml
<add key="App:BaseUrl" value="https://localhost:44300" />
```

> ⚠️ The **secret key** and **webhook secret** are read **only server-side** and
> never emitted to the browser.

---

## 6. Run locally

1. Open **`SimpleStripeApp.sln`** in Visual Studio.
2. Make sure the project runs over **HTTPS** (IIS Express shows an
   `https://localhost:44300` URL). Confirm `App:BaseUrl` matches that URL.
3. Press **F5**. The home page opens.
4. Click **Register**, create an account → you're redirected to **Payment**.
5. Click **Pay now with Stripe** → you're sent to Stripe's hosted checkout.
6. Pay with a **test card**:
   - Card: `4242 4242 4242 4242`
   - Expiry: any future date · CVC: any 3 digits · ZIP: any
7. Stripe redirects you back to **PaymentSuccess.aspx**, which **verifies the
   payment server-side**, marks it paid, then forwards you to the **Dashboard**.
8. Log out and log back in → you go **straight to the Dashboard** (already paid).

More test cards: <https://stripe.com/docs/testing>.

---

## 7. Stripe webhook setup (recommended)

The app confirms payment two ways: (a) server-side verification on the success
page, and (b) a signed **webhook**. Either is sufficient; together they're robust.
Both paths use the same idempotent `Payments_MarkPaid` so a payment is never
processed twice.

### Local testing with the Stripe CLI
1. Install the **Stripe CLI**: <https://stripe.com/docs/stripe-cli>.
2. Log in: `stripe login`.
3. Forward events to your running app's handler:
   ```
   stripe listen --forward-to https://localhost:44300/Handlers/StripeWebhook.ashx --skip-verify
   ```
   The CLI prints a **webhook signing secret** (`whsec_…`). Put it in `Web.config`:
   ```xml
   <add key="Stripe:WebhookSecret" value="whsec_xxxxxxxx" />
   ```
   (`--skip-verify` lets the CLI accept the IIS Express dev TLS certificate.)
4. Complete a test payment — you'll see `checkout.session.completed` forwarded,
   and the payment row flip to **Paid**.

### Production webhook
In **Developers → Webhooks → Add endpoint**:
- URL: `https://your-domain/Handlers/StripeWebhook.ashx`
- Events: `checkout.session.completed` (and optionally
  `checkout.session.expired`, `checkout.session.async_payment_succeeded`,
  `checkout.session.async_payment_failed`).
- Copy the endpoint's **Signing secret** into `Stripe:WebhookSecret`.

---

## 8. How the payment flow works

1. Logged-in user opens **Payment.aspx**.
2. Server calls Stripe to **create a Checkout Session** and writes a **Pending**
   `Payments` row (with the `StripeSessionId`).
3. User is redirected to **Stripe Checkout** and pays.
4. Stripe redirects to **PaymentSuccess.aspx?session_id=…**.
5. Server **retrieves the session from Stripe** and checks `payment_status == paid`
   (the redirect alone is never trusted). The row must belong to the current user.
6. On confirmation, `Payments_MarkPaid` sets the row to **Paid** (idempotent) and
   stores the **PaymentIntentId**.
7. A **webhook** independently confirms the same event (also idempotent).
8. User is forwarded to **Dashboard.aspx**.

---

## 9. Security summary

- **Passwords:** PBKDF2 (100k iterations) with a 128-bit per-user random salt;
  plain text is never stored; verification is constant-time.
- **SQL injection:** every query is a parameterized stored-procedure call.
- **Auth:** Forms Authentication; `Dashboard`, `Payment`, `PaymentSuccess` deny
  anonymous users in `Web.config`, and code re-checks auth + payment status.
- **Stripe secrets:** secret key and webhook secret live only in `Web.config`
  and are used only in server-side code.
- **Payment verification:** confirmed via the Stripe API server-side, not the
  redirect; webhook signatures verified with HMAC-SHA256 + timestamp tolerance.
- **Idempotency:** `Payments_MarkPaid` only transitions a non-paid row, so
  duplicate webhook deliveries / success-page races cannot double-process.
- **Open redirect:** post-login `ReturnUrl` is restricted to local URLs.
- **HTTPS:** use HTTPS everywhere in production (and set `App:BaseUrl` to it).

---

## 10. Deploy to IIS

1. In Visual Studio: **Build → Publish** (Folder profile) → publish to a folder,
   **or** right-click the project → **Publish** → **Web Deploy / Folder**.
2. On the server, install the **.NET Framework 4.5+** runtime and the IIS
   **ASP.NET 4.x** feature (`dism`/Server Manager → Web Server (IIS) → ASP.NET 4.x).
3. Copy the published output to e.g. `C:\inetpub\wwwroot\SimpleStripeApp`.
4. In **IIS Manager**:
   - Create a **new Application** (or site) pointing at that folder.
   - Use an **Application Pool** set to **.NET CLR v4.0**, **Integrated** pipeline.
5. Bind **HTTPS** with a valid certificate; set `App:BaseUrl` to the public URL.
6. Grant the app-pool identity **SQL Server** access (create a login/user mapped
   to the `SimpleStripeApp` DB with execute rights on the procedures), or use a
   SQL-auth connection string.
7. Put the **live/real Stripe keys** and the **production webhook secret** in the
   server's `Web.config` (keep them out of source control).
8. Register the production webhook endpoint (section 7).

---

## 11. Default behavior / notes

- Amounts are entered in major units (e.g. `19.99`) and converted to Stripe's
  minor units (cents) automatically. The default `App:Amount`/`Currency` assume a
  2-decimal currency (USD, EUR, GBP, …). Zero-decimal currencies (e.g. JPY) would
  need a small tweak in `StripePaymentHelper.ToMinorUnits`.
- Dates are stored/displayed in **UTC**.
- No NuGet packages are required — the solution builds out of the box.
