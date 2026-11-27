<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentCancel.aspx.cs" Inherits="SimpleStripeApp.PaymentCancel" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Payment cancelled &mdash; SimpleStripeApp</title>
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
                            <div class="status-icon cancel mb-3">&times;</div>
                            <h1 class="h4 mb-2">Payment cancelled</h1>
                            <p class="text-muted mb-4">
                                No charge was made. You can try again whenever you're ready.
                            </p>
                            <a href="Payment.aspx" class="btn btn-primary w-100 mb-2">Try payment again</a>
                            <a href="Default.aspx" class="btn btn-link text-muted">Back to home</a>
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
