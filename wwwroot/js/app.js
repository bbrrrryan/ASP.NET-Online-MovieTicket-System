// Initiate GET request (AJAX-supported)
$(document).on('click', '[data-get]', e => {
    e.preventDefault();
    const url = e.target.dataset.get;
    location = url || location;
});

// Trim input
$('[data-trim]').on('change', e => {
    e.target.value = e.target.value.trim();
});

console.log("Live");
$('#myModal').on('shown.bs.modal', function () {
    $('#myInput').trigger('focus')
})

// ============================================================================
// Nav Bar / Slide Bar Function
// ============================================================================
$(document).ready(function () {
    $('.menu-toggle').on('click', function () {
        $('.sidebar').toggleClass('active');
        $('.content').toggleClass('full-width');
        if ($('.sidebar').hasClass('active')) {
            $('.menu-toggle i').removeClass('fas fa-bars').addClass('fas fa-times');
        }
        else {
            $('.menu-toggle i').removeClass('fas fa-times').addClass('fas fa-bars');
        }
    });
});