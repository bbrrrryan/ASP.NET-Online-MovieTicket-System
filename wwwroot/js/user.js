$(document).ready(function () {
    function initSlideshow() {
        let currentIndex = 0;
        const $items = $('.carousel-item');
        const totalItems = $items.length;

        // Show the current item with fade-in effect
        function showItem(index) {
            $items.removeClass('active'); // Remove 'active' class from all items
            $items.eq(index).addClass('active'); // Add 'active' class to the current item
        }

        // Initialize the first item to be visible
        showItem(currentIndex);

        // Auto-slideshow: Change slide every 5 seconds
        setInterval(function () {
            currentIndex = (currentIndex + 1) % totalItems; // Loop back to the first slide
            showItem(currentIndex);
        }, 5000);

        // Manual navigation using arrows
        $('.arrow.left').click(function () {
            currentIndex = (currentIndex === 0) ? totalItems - 1 : currentIndex - 1;
            showItem(currentIndex);
        });

        $('.arrow.right').click(function () {
            currentIndex = (currentIndex === totalItems - 1) ? 0 : currentIndex + 1;
            showItem(currentIndex);
        });
    }

    // Initialize modal functionality
    function initModal() {
        const $modal = $('#trailerModal').hide(); // Ensure modal is hidden on page load

        $('.trailerButton').click(function (event) {
            event.preventDefault();

            const trailerUrl = $(this).data('trailer-url');

            // Set the trailer video source in the iframe
            $('#trailerIframe').attr('src', trailerUrl);

            // Show the modal
            $modal.css('display', 'flex');
        });

        $('.close').click(function () {
            $modal.hide();
            $('#trailerIframe').attr('src', ''); // Stop the video when modal closes
        });

        // Prevent closing the modal when clicking outside (optional behavior)
        $(window).click(function (event) {
            if ($(event.target).is($modal)) {
                // You can leave this empty to block the close behavior when clicking outside
            }
        });
    }

    // Initialize both functions
    initSlideshow();
    initModal();
});
$(document).ready(function () {
    // Toggle icons and clear input when "X" is clicked
    $('.search-button').click(function (e) {
        // Check if the 'X' icon is visible
        if ($('#clearIcon').is(':visible')) {
            e.preventDefault(); // Prevent form submission
            $('#searchInput').val(''); // Clear the input field
            $('#clearIcon').hide(); // Hide the X icon
            $('#searchIcon').show(); // Show the search icon
            $('#searchInput').focus(); // Keep focus on the input
        }
    });

    // Show/Hide icons based on input
    $('#searchInput').on('input', function () {
        if ($(this).val().length > 0) {
            $('#searchIcon').hide(); // Hide the search icon
            $('#clearIcon').show(); // Show the X icon
        } else {
            $('#searchIcon').show(); // Show the search icon
            $('#clearIcon').hide(); // Hide the X icon
        }
    });
});
