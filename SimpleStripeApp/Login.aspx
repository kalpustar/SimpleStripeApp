<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SimpleStripeApp.Login" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Login &mdash; SimpleStripeApp</title>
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
                            <h1 class="h4 mb-1">Welcome back</h1>
                            <p class="text-muted mb-4">Sign in to continue to your dashboard.</p>

                            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger py-2">
                                <asp:Literal ID="litMessage" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label class="form-label" for="<%= txtEmail.ClientID %>">Email address</label>
                                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control"
                                    placeholder="you@example.com" autocomplete="username" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Email is required."
                                    ValidationGroup="login" />
                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
                                    CssClass="text-danger small" Display="Dynamic"
                                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                    ErrorMessage="Enter a valid email address." ValidationGroup="login" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"
                                    placeholder="Your password" autocomplete="current-password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Password is required."
                                    ValidationGroup="login" />
                            </div>

                            <div class="d-flex justify-content-between align-items-center mb-4">
                                <div class="form-check">
                                    <asp:CheckBox ID="chkRemember" runat="server" CssClass="form-check-input" />
                                    <label class="form-check-label" for="<%= chkRemember.ClientID %>">Remember me</label>
                                </div>
                            </div>

                            <asp:Button ID="btnLogin" runat="server" Text="Sign in" ValidationGroup="login"
                                CssClass="btn btn-primary w-100" OnClick="btnLogin_Click" />

                            <p class="text-center text-muted mt-4 mb-0">
                                No account? <a href="Register.aspx">Create one</a>
                            </p>
                        </div>
                    </div>
                    <p class="text-center mt-3"><a href="Default.aspx" class="text-muted small">&larr; Back to home</a></p>
                </div>
            </div>
        </div>
        <script src="lib/bootstrap/bootstrap.bundle.min.js"></script>
        <script src="Scripts/site.js"></script>
    </form>
</body>
</html>
