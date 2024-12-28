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
                    data: { query: searchQuery },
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

//Seat Selected
$(document).ready(function() {
        let selectedSeats = [];

    // When a seat is clicked
    $('.seat.available').click(function() {
            const seatId = $(this).data('seat-id');  // Get the seat ID

    // Toggle seat selection
    if ($(this).hasClass('selected')) {
        $(this).removeClass('selected').css('background-color', '#4CAF50'); // Reset the color
                selectedSeats = selectedSeats.filter(seat => seat !== seatId); // Remove from selected seats array
            } else {
        $(this).addClass('selected').css('background-color', '#ff9800'); // Change color to selected
    selectedSeats.push(seatId); // Add to selected seats array
            }

    // Update the hidden input for seatIds (as JSON array)
    $('#seatIds').val(JSON.stringify(selectedSeats)); // Convert array to string format

    // Update the confirm button text
    $('.confirm-button').text(`Confirm - ${selectedSeats.length} ticket(s)`);

        });

    // Cancel button logic
    $('.cancel-button').click(function() {
        // Reset selected seats array
        selectedSeats = [];

    // Reset the seat colors and 'selected' class
    $('.seat.selected').removeClass('selected').css('background-color', '#4CAF50');

    // Clear the hidden input for seatIds
    $('#seatIds').val('[]');

    // Reset the confirm button text
    $('.confirm-button').text('Confirm - 0 ticket(s)');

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

//Live Chart
$(document).ready(function () {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .build();

    connection.start()
        .then(() => {
            console.log("Connected to SignalR Hub");
        })
        .catch(err => console.error("SignalR Connection Error: ", err.toString()));

    const $chatContainer = $("#chatContainer");
    const $chatArea = $("#chatArea");
    const $typingIndicator = $("#typingIndicator");
    const $chatToggleButton = $("#chatToggleButton");

    // Set a static user name
    const user = "User";  // You can change this to any static name or generate dynamically

    // Show a custom info message (this can simulate TempData["Info"] as a static message)
    const infoMessage = "Your message has been sent successfully."; // Custom Info Message

    connection.on("ReceiveMessage", (user, message) => {
        // Hide typing indicator after response
        $typingIndicator.hide();

        // Create the bot's reply bubble with similar styling as initial message
        const botBubble = $("<div></div>")
            .addClass("chat-bubble bot")
            .text(`Admin: ${message}`)
            .css({
                "background": "#FFEE00",
                "color": "#111",
                "padding": "15px",
                "border-radius": "15px",
                "margin-bottom": "10px",
                "font-size": "16px",
                "max-width": "80%",
                "word-wrap": "break-word",
                "margin-left": "auto"
            });

        $chatArea.append(botBubble);

        // After bot's response, display the info message
        const infoBubble = $("<div></div>")
            .addClass("chat-bubble info")
            .text(infoMessage)
            .css({
                "background": "#FFEE00",
                "color": "#111",
                "padding": "15px"
            });

        $chatArea.append(infoBubble);
        $chatArea.scrollTop($chatArea[0].scrollHeight);
    });

    $("#sendButton").click(() => {
        const message = $.trim($("#messageInput").val());

        if (!message) {
            // Show info message in the chat instead of an alert
            const infoBubble = $("<div></div>")
                .addClass("chat-bubble info")
                .text("Please enter your question.")  // Custom info message instead of alert
                .css({
                    "background": "#f8d7da", // Red background to indicate error or missing input
                    "color": "#111",
                    "padding": "15px"
                });

            $chatArea.append(infoBubble);
            $chatArea.scrollTop($chatArea[0].scrollHeight);
            return;
        }

        // Create the user's message bubble
        const userBubble = $("<div></div>")
            .addClass("chat-bubble user")
            .text(`${user}: ${message}`)
            .css({
                "background": "#333",
                "color": "#FFEE00",
                "padding": "15px",
                "border-radius": "15px",
                "margin-bottom": "10px",
                "font-size": "16px",
                "max-width": "80%",
                "word-wrap": "break-word",
                "text-align": "left"
            });

        $chatArea.append(userBubble);

        // Show the typing indicator before sending
        $typingIndicator.show();

        // Clear the message input field
        $("#messageInput").val("");

        // Simulate typing delay of 3 seconds before invoking the bot's response
        setTimeout(() => {
            connection.invoke("SendMessage", message)
                .catch(err => console.error(err.toString()));
        }, 3000); // 3-second delay

        $chatArea.scrollTop($chatArea[0].scrollHeight);
    });

    $("#chatToggleButton").click(() => {
        $chatContainer.toggle();
        $chatToggleButton.hide();
    });

    $("#closeChatButton").click(() => {
        $chatContainer.hide();
        $chatToggleButton.show();
    });
});

//Movie Rating
$(document).ready(function () {
    const $stars = $('.star');
    const $ratingInput = $('#rating');

    // Handle mouseover to highlight stars
    $stars.on('mouseover', function () {
        const value = $(this).data('value');
        highlightStars(value);
    });

    // Reset stars when mouse leaves
    $stars.on('mouseout', function () {
        const value = $ratingInput.val();
        highlightStars(value);
    });

    // Set the rating when a star is clicked
    $stars.on('click', function () {
        const value = $(this).data('value');
        $ratingInput.val(value);
        highlightStars(value);
    });

    // Function to highlight the stars based on value
    function highlightStars(value) {
        $stars.each(function () {
            const starValue = $(this).data('value');
            if (starValue <= value) {
                $(this).css('color', 'gold');  // Highlight the star
            } else {
                $(this).css('color', 'lightgray');  // Reset to light gray
            }
        });
    }
});

// 快捷键监听 Ctrl + L (执行登出操作)
$(document).keydown(function (event) {
    if (event.ctrlKey && event.key === 'l') {
        event.preventDefault();  // 阻止默认行为

        // 发送 AJAX 请求到 AccountController 的 Logout 方法
        $.ajax({
            url: '/Account/Logout',  // 指向正确的控制器和方法
            type: 'GET',             // 或 'POST'，根据你的需求
            data: { returnURL: window.location.href },  // 可以传递当前页面的 URL 作为返回地址
            success: function (response) {
                if (response.success) {
                    window.location.href = response.redirectURL || '/';  // 重定向到首页或者指定 URL
                }
            },
            error: function (xhr, status, error) {
                console.error('Logout failed:', error);
            }
        });
    }
});