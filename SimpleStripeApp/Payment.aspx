<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="SimpleStripeApp.Payment" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Complete your payment &mdash; SimpleStripeApp</title>
    <link href="lib/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body class="auth-body">
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-sm-10 col-md-7 col-lg-5">
                    <div class="text-center mb-4">
                        <a href="Default.aspx" class="navbar-brand fw-bold fs-4 text-decoration-none">
                            <span class="brand-dot"></span> SimpleStripeApp
                        </a>
                    </div>
                    <div class="card shadow-sm auth-card">
                        <div class="card-body p-4 p-md-5">
                            <h1 class="h4 mb-1">Complete your subscription</h1>
                            <p class="text-muted mb-4">
                                You're one step away from your dashboard. Payment is handled securely by Stripe.
                            </p>

                            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger py-2">
                                <asp:Literal ID="litMessage" runat="server" />
                            </asp:Panel>

                            <div class="order-summary border rounded-3 p-3 mb-4">
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Plan</span>
                                    <span class="fw-semibold"><asp:Literal ID="litProductName" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Currency</span>
                                    <span class="fw-semibold"><asp:Literal ID="litCurrency" runat="server" /></span>
                                </div>
                                <hr class="my-2" />
                                <div class="d-flex justify-content-between align-items-center">
                                    <span class="fw-semibold">Total due</span>
                                    <span class="fs-4 fw-bold"><asp:Literal ID="litAmount" runat="server" /></span>
                                </div>
                            </div>

                            <asp:Button ID="btnPay" runat="server" Text="Pay now with Stripe"
                                CssClass="btn btn-primary w-100 btn-lg" OnClick="btnPay_Click" />

                            <p class="text-center text-muted small mt-3 mb-0">
                                <span class="lock">&#128274;</span> You'll be redirected to Stripe's secure checkout.
                            </p>
                            <p class="text-center mt-3 mb-0">
                                <asp:LinkButton ID="btnLogout" runat="server" CssClass="text-muted small"
                                    CausesValidation="false" OnClick="btnLogout_Click">Sign out</asp:LinkButton>
                            </p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script src="lib/bootstrap/bootstrap.bundle.min.js"></script>
        <script src="Scripts/site.js"></script>
    </form>
</body>
</html>
