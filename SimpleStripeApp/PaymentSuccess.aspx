<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentSuccess.aspx.cs" Inherits="SimpleStripeApp.PaymentSuccess" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Payment status &mdash; SimpleStripeApp</title>
    <link href="lib/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body class="auth-body">
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-sm-10 col-md-7 col-lg-5">
                    <div class="card shadow-sm auth-card text-center">
                        <div class="card-body p-4 p-md-5">
                            <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
                                <div class="status-icon success mb-3">&#10003;</div>
                                <h1 class="h4 mb-2">Payment successful</h1>
                                <p class="text-muted mb-4">
                                    Thanks! Your subscription is active. Redirecting you to your dashboard&hellip;
                                </p>
                                <a href="Dashboard.aspx" class="btn btn-primary w-100">Go to dashboard</a>
                            </asp:Panel>

                            <asp:Panel ID="pnlPending" runat="server" Visible="false">
                                <div class="status-icon pending mb-3">&#8230;</div>
                                <h1 class="h4 mb-2">Payment not confirmed yet</h1>
                                <p class="text-muted mb-4">
                                    <asp:Literal ID="litPendingMessage" runat="server" />
                                </p>
                                <a href="Payment.aspx" class="btn btn-outline-secondary w-100">Back to payment</a>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:Literal ID="litRedirectScript" runat="server" />
        <script src="lib/bootstrap/bootstrap.bundle.min.js"></script>
        <script src="Scripts/site.js"></script>
    </form>
</body>
</html>
