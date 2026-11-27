<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SimpleStripeApp.Default" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="useable-verification" content="HMVHuIjkZep5LRFQvZmIC30x" />
    <title>SimpleStripeApp &mdash; Simple, Secure Subscriptions</title>
    <link href="lib/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navbar -->
        <nav class="navbar navbar-expand-lg navbar-light bg-white border-bottom sticky-top">
            <div class="container">
                <a class="navbar-brand fw-bold" href="Default.aspx">
                    <span class="brand-dot"></span> SimpleStripeApp
                </a>
                <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#nav">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="nav">
                    <ul class="navbar-nav ms-auto mb-2 mb-lg-0 align-items-lg-center">
                        <li class="nav-item"><a class="nav-link" href="#home">Home</a></li>
                        <li class="nav-item"><a class="nav-link" href="#pricing">Pricing</a></li>
                        <li class="nav-item"><a class="nav-link" href="Login.aspx">Login</a></li>
                        <li class="nav-item ms-lg-2">
                            <a class="btn btn-primary btn-sm px-3" href="Register.aspx">Register</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>

        <!-- Hero / Home -->
        <header id="home" class="hero text-center">
            <div class="container">
                <h1 class="display-5 fw-bold mb-3">Access your dashboard in minutes</h1>
                <p class="lead text-muted mx-auto" style="max-width: 640px;">
                    SimpleStripeApp is a minimal, secure membership app. Create an account,
                    complete a one-time Stripe payment, and unlock your private dashboard.
                </p>
                <div class="d-flex gap-2 justify-content-center mt-4">
                    <a href="Login.aspx" class="btn btn-primary btn-lg px-4">Login</a>
                    <a href="Register.aspx" class="btn btn-outline-secondary btn-lg px-4">Create account</a>
                </div>
            </div>
        </header>

        <!-- Pricing -->
        <section id="pricing" class="py-5">
            <div class="container">
                <div class="text-center mb-4">
                    <h2 class="fw-bold">Simple pricing</h2>
                    <p class="text-muted">One plan. Everything included.</p>
                </div>
                <div class="row justify-content-center">
                    <div class="col-md-6 col-lg-5">
                        <div class="card shadow-sm pricing-card">
                            <div class="card-body p-4 text-center">
                                <h5 class="text-uppercase text-muted mb-2">
                                    <asp:Literal ID="litProductName" runat="server" />
                                </h5>
                                <div class="price mb-3">
                                    <span class="display-4 fw-bold">
                                        <asp:Literal ID="litPrice" runat="server" />
                                    </span>
                                    <span class="text-muted">
                                        / <asp:Literal ID="litCurrency" runat="server" />
                                    </span>
                                </div>
                                <ul class="list-unstyled text-start mx-auto mb-4" style="max-width: 280px;">
                                    <li class="mb-2">&#10003; Secure Stripe Checkout</li>
                                    <li class="mb-2">&#10003; Private member dashboard</li>
                                    <li class="mb-2">&#10003; Instant access after payment</li>
                                </ul>
                                <a href="Register.aspx" class="btn btn-primary w-100">Get started</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Footer -->
        <footer class="py-4 border-top">
            <div class="container text-center text-muted small">
                &copy; <asp:Literal ID="litYear" runat="server" /> SimpleStripeApp. Built with ASP.NET Web Forms &amp; Stripe.
            </div>
        </footer>

        <script src="lib/bootstrap/bootstrap.bundle.min.js"></script>
        <script src="Scripts/site.js"></script>
    </form>
</body>
</html>
