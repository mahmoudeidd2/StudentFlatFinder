// Student Flat Finder - photo gallery on listing pages (Part 24: loaded only by Content-Listing.liquid).
(function () {
    document.querySelectorAll('[data-ff-gallery]').forEach(function (gallery) {
        var main = gallery.querySelector('.ff-gallery__main');
        var buttons = gallery.querySelectorAll('.ff-gallery__thumbs button');

        buttons.forEach(function (button) {
            button.addEventListener('click', function () {
                main.src = button.getAttribute('data-src');
                buttons.forEach(function (b) { b.classList.remove('active'); });
                button.classList.add('active');
            });
        });
    });
})();
