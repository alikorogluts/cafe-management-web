// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


document.addEventListener("DOMContentLoaded", function () {
    var currentLocation = window.location.href;
    var menuItems = document.querySelectorAll("#accordionSidebar .nav-link");

    menuItems.forEach(function (item) {
        item.classList.remove("active");

        if (item.href === currentLocation) {
            item.classList.add("active");
        }
    });
});




