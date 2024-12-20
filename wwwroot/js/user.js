//Slide show and the Trailer Model
$(document).ready(function () {
    function initSlideshow() {
        let currentIndex = 0;
        const $items = $('.carousel-item');
        const totalItems = $items.length;

        function showItem(index) {
            $items.removeClass('active');
            $items.eq(index).addClass('active');
        }

        showItem(currentIndex);

        setInterval(function () {
            currentIndex = (currentIndex + 1) % totalItems;
            showItem(currentIndex);
        }, 5000);

        $('.arrow.left').click(function () {
            currentIndex = (currentIndex === 0) ? totalItems - 1 : currentIndex - 1;
            showItem(currentIndex);
        });

        $('.arrow.right').click(function () {
            currentIndex = (currentIndex === totalItems - 1) ? 0 : currentIndex + 1;
            showItem(currentIndex);
        });
    }

    function initModal() {
        const $modal = $('#trailerModal').hide();

        $('.trailerButton').click(function (event) {
            event.preventDefault();
            const trailerUrl = $(this).data('trailer-url');
            $('#trailerIframe').attr('src', trailerUrl);
            $modal.css('display', 'flex');
        });

        $('.close').click(function () {
            $modal.hide();
            $('#trailerIframe').attr('src', '');
        });

        $(window).click(function (event) {
            if ($(event.target).is($modal)) {
            }
        });
    }

    initSlideshow();
    initModal();
});

//Ajax Search Bar Function 
$(document).ready(function () {
    let timer = null;

    $('#searchInput').on('input', function () {
        const searchQuery = $(this).val().trim();

        if (searchQuery) {
            $('#clearIcon').show();
            $('#searchIcon').hide();
        } else {
            $('#clearIcon').hide();
            $('#searchIcon').show();
        }

        clearTimeout(timer);

        timer = setTimeout(() => {
            if (searchQuery) {
                $.ajax({
                    url: '/Home/SearchMovies',
                    type: 'GET',
                    data: { name: searchQuery },
                    success: function (response) {
                        $('#searchResults').empty();

                        if (response.length > 0) {
                            $('#searchResults').addClass('show');

                            response.forEach(movie => {
                                const movieItem = ` 
                                    <a href="javascript:void(0);" class="searchmovie-link" data-movie-id="${movie.movieId}">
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
                $('#searchResults').removeClass('show');
            }
        }, 500);
    });

    $('#clear-button').on('click', function () {
        $('#searchInput').val('');
        $('#clearIcon').hide();
        $('#searchIcon').show();
        $('#searchResults').empty().removeClass('show');
    });

    $('#searchResults').on('click', '.searchmovie-link', function () {
        $('#searchInput').val('').trigger('input');
        $('#searchResults').removeClass('show');
        const movieId = $(this).data('movie-id');
        window.location.href = '/Movie/MovieInfo/' + movieId;
    });
});


//Show Time show Trailer
$(document).ready(function () {
    const $videoIframe = $('#banner-video');
    const videoSrc = $videoIframe.attr('src');

    // Play video on hover
    $('.video-overlay').on('mouseenter', function () {
        // Set autoplay=1 to start the video when hovered
        $videoIframe.attr('src', videoSrc.replace('autoplay=0', 'autoplay=1'));
    });

    // Pause video when mouse leaves
    $('.video-overlay').on('mouseleave', function () {
        // Set autoplay=0 to stop the video when not hovered
        $videoIframe.attr('src', videoSrc.replace('autoplay=1', 'autoplay=0'));
    });
});

//Data Get
$(document).on('click', '[data-get]', e => {
    e.preventDefault();
    const url = e.target.dataset.get;
    location = url || location;
});

//Data Trim
$('[data-trim]').on('change', e => {
    e.target.value = e.target.value.trim();
});
