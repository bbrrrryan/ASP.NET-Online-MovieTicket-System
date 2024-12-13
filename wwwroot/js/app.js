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

//Hidden form
// JavaScript to toggle the Add Category form
document.getElementById("addCategoryButton").addEventListener("click", function () {
    document.getElementById("addCategoryForm").style.display = "block";
    this.style.display = "none";
});

document.getElementById("cancelCategoryFormButton").addEventListener("click", function () {
    document.getElementById("addCategoryForm").style.display = "none";
    document.getElementById("addCategoryButton").style.display = "inline-block";
});

// JavaScript to toggle the Add Movie form
document.getElementById("addMovieButton").addEventListener("click", function () {
    document.getElementById("addMovieForm").style.display = "block";
    this.style.display = "none";
});

document.getElementById("cancelMovieFormButton").addEventListener("click", function () {
    document.getElementById("addMovieForm").style.display = "none";
    document.getElementById("addMovieButton").style.display = "inline-block";
});

// Preview image logic
document.getElementById("Image").addEventListener("change", function (event) {
    const input = event.target;
    const file = input.files[0];
    const preview = document.getElementById("previewImage");

    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            preview.src = e.target.result;
        };
        reader.readAsDataURL(file);
    }
});