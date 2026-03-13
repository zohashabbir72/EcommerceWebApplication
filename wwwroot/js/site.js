// Site wide JavaScript

// Mobile menu toggle
document.addEventListener('DOMContentLoaded', function () {
    // Any site-wide initialization
    console.log('Ecommerce MVC - Figma Design');
});

// Countdown Timer
function updateCountdown() {
    // Set the date we're counting down to
    var countDownDate = new Date();
    countDownDate.setDate(countDownDate.getDate() + 4); // 4 days from now

    // Update every second
    var x = setInterval(function () {
        var now = new Date().getTime();
        var distance = countDownDate - now;

        var days = Math.floor(distance / (1000 * 60 * 60 * 24));
        var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
        var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
        var seconds = Math.floor((distance % (1000 * 60)) / 1000);

        $('#days').text(days.toString().padStart(2, '0'));
        $('#hours').text(hours.toString().padStart(2, '0'));
        $('#mins').text(minutes.toString().padStart(2, '0'));
        $('#secs').text(seconds.toString().padStart(2, '0'));

        if (distance < 0) {
            clearInterval(x);
            $('#countdown').html('<div class="bg-secondary text-white p-2 rounded">Offer Expired</div>');
        }
    }, 1000);
}

$(document).ready(function () {
    updateCountdown();
});