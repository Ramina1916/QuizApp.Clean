(function () {
    "use strict";

    // Show "Go back" only when the browser has a page to return to.
    var buttons = document.querySelectorAll('[data-action="go-back"]');

    buttons.forEach(function (button) {
        if (window.history.length > 1) {
            button.hidden = false;
        }

        button.addEventListener("click", function () {
            window.history.back();
        });
    });
})();
