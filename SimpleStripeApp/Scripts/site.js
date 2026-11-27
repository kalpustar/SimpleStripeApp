// ============================================================================
// SimpleStripeApp - site.js
// Small, progressive-enhancement helpers. The app works without JavaScript;
// this only improves the experience.
// ============================================================================
(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {

        // Disable submit buttons on click to prevent accidental double posts
        // (e.g. creating two Stripe Checkout sessions).
        var forms = document.querySelectorAll("form");
        Array.prototype.forEach.call(forms, function (form) {
            form.addEventListener("submit", function () {
                var buttons = form.querySelectorAll('input[type="submit"], button[type="submit"]');
                Array.prototype.forEach.call(buttons, function (btn) {
                    // Let ASP.NET postback fire first, then visually disable.
                    setTimeout(function () {
                        btn.setAttribute("disabled", "disabled");
                        if (btn.tagName === "INPUT" && btn.value) {
                            btn.value = "Please wait…";
                        }
                    }, 0);
                });
            });
        });

    });
})();
