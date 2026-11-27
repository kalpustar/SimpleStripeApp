<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SimpleStripeApp.Register" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Create account &mdash; SimpleStripeApp</title>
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
                            <h1 class="h4 mb-1">Create your account</h1>
                            <p class="text-muted mb-4">It only takes a moment.</p>

                            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert py-2">
                                <asp:Literal ID="litMessage" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label class="form-label" for="<%= txtFullName.ClientID %>">Full name</label>
                                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Jane Doe" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Full name is required."
                                    ValidationGroup="reg" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label" for="<%= txtEmail.ClientID %>">Email address</label>
                                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control"
                                    placeholder="you@example.com" autocomplete="username" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Email is required."
                                    ValidationGroup="reg" />
                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
                                    CssClass="text-danger small" Display="Dynamic"
                                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                    ErrorMessage="Enter a valid email address." ValidationGroup="reg" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"
                                    placeholder="At least 8 characters" autocomplete="new-password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Password is required."
                                    ValidationGroup="reg" />
                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword"
                                    CssClass="text-danger small" Display="Dynamic"
                                    ValidationExpression="^.{8,}$"
                                    ErrorMessage="Password must be at least 8 characters." ValidationGroup="reg" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label" for="<%= txtConfirm.ClientID %>">Confirm password</label>
                                <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" CssClass="form-control"
                                    placeholder="Re-enter password" autocomplete="new-password" />
                                <asp:CompareValidator runat="server" ControlToValidate="txtConfirm"
                                    ControlToCompare="txtPassword" Operator="Equal" Type="String"
                                    CssClass="text-danger small" Display="Dynamic"
                                    ErrorMessage="Passwords do not match." ValidationGroup="reg" />
                            </div>

                            <asp:Button ID="btnRegister" runat="server" Text="Create account" ValidationGroup="reg"
                                CssClass="btn btn-primary w-100" OnClick="btnRegister_Click" />

                            <p class="text-center text-muted mt-4 mb-0">
                                Already have an account? <a href="Login.aspx">Sign in</a>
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
