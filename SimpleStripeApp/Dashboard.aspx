<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="SimpleStripeApp.Dashboard" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Dashboard &mdash; SimpleStripeApp</title>
    <link href="lib/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Top bar -->
        <nav class="navbar navbar-light bg-white border-bottom">
            <div class="container">
                <span class="navbar-brand fw-bold">
                    <span class="brand-dot"></span> SimpleStripeApp
                </span>
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-outline-secondary btn-sm"
                    CausesValidation="false" OnClick="btnLogout_Click" />
            </div>
        </nav>

        <main class="container py-5">
            <div class="mb-4">
                <h1 class="h3 mb-1">Welcome, <asp:Literal ID="litFullName" runat="server" />!</h1>
                <p class="text-muted mb-0">Here's your account overview.</p>
            </div>

            <div class="row g-4">
                <div class="col-md-6">
                    <div class="card dash-card h-100 shadow-sm">
                        <div class="card-body">
                            <h6 class="text-muted text-uppercase small mb-3">Account</h6>
                            <dl class="row mb-0">
                                <dt class="col-5 text-muted fw-normal">Name</dt>
                                <dd class="col-7 fw-semibold text-end"><asp:Literal ID="litName" runat="server" /></dd>
                                <dt class="col-5 text-muted fw-normal">Email</dt>
                                <dd class="col-7 fw-semibold text-end"><asp:Literal ID="litEmail" runat="server" /></dd>
                                <dt class="col-5 text-muted fw-normal">Status</dt>
                                <dd class="col-7 text-end">
                                    <span class="badge bg-success-subtle text-success-emphasis border border-success-subtle">
                                        <asp:Literal ID="litStatus" runat="server" />
                                    </span>
                                </dd>
                            </dl>
                        </div>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="card dash-card h-100 shadow-sm">
                        <div class="card-body">
                            <h6 class="text-muted text-uppercase small mb-3">Subscription &amp; payment</h6>
                            <dl class="row mb-0">
                                <dt class="col-5 text-muted fw-normal">Plan</dt>
                                <dd class="col-7 fw-semibold text-end"><asp:Literal ID="litPlan" runat="server" /></dd>
                                <dt class="col-5 text-muted fw-normal">Amount</dt>
                                <dd class="col-7 fw-semibold text-end"><asp:Literal ID="litAmount" runat="server" /></dd>
                                <dt class="col-5 text-muted fw-normal">Paid on</dt>
                                <dd class="col-7 fw-semibold text-end"><asp:Literal ID="litPaidDate" runat="server" /></dd>
                                <dt class="col-5 text-muted fw-normal">Transaction</dt>
                                <dd class="col-7 text-end"><code class="small"><asp:Literal ID="litTxnId" runat="server" /></code></dd>
                            </dl>
                        </div>
                    </div>
                </div>
            </div>

            <div class="alert alert-light border mt-4 mb-0">
                <span class="me-2">&#128274;</span>
                This is a protected page. Only authenticated users with a verified payment can view it.
            </div>
        </main>

        <script src="lib/bootstrap/bootstrap.bundle.min.js"></script>
        <script src="Scripts/site.js"></script>
    </form>
</body>
</html>
