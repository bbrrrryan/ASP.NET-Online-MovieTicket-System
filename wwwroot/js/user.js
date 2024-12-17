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
    let timer = null;

    // Event handler for typing in the search bar
    $('#searchInput').on('input', function () {
        const searchQuery = $(this).val().trim();

        // Clear previous timer
        clearTimeout(timer);

        // Add a debounce timer
        timer = setTimeout(() => {
            if (searchQuery) {
                $.ajax({
                    url: '/Home/SearchMovies', // Replace with your controller action
                    type: 'GET',
                    data: { name: searchQuery },
                    success: function (response) {
                        // Clear previous results
                        $('#searchResults').empty();

                        if (response.length > 0) {
                            // Show the dropdown
                            $('#searchResults').addClass('show');

                            // Populate the dropdown with movie results
                            response.forEach(movie => {
                                const movieItem = `
                                    <a href="/Home/MovieDetails/${movie.movieId}" class="searchmovie-link">
                                        <div class="searchmovie-item">
                                            <img src="/poster/${movie.moviePoster}" alt="${movie.movieName}" class="searchmovie-poster">
                                            <div class="searchmovie-details">
                                                <h3>${movie.movieName}</h3>
                                            </div>
                                        </div>
                                    </a>`;
                                $('#searchResults').append(movieItem);
                            });
                        } else {
                            $('#searchResults').html('<p>No movies found.</p>').addClass('show');
                        }
                    },
                    error: function () {
                        $('#searchResults').html('<p>An error occurred. Please try again.</p>').addClass('show');
                    }
                });
            } else {
                $('#searchResults').removeClass('show'); // Hide the dropdown if empty
            }
        }, 500); // 500ms debounce
    });
});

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
