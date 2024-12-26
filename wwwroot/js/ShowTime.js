function updateSeatsAvailable(showTimeId) {
    $.get('@Url.Action("GetSeatsAvailable", "Admin")', { showTimeId: showTimeId }, function (data) {
        if (data.success) {
            // Update the SeatsAvailable column with the new count
            $('#seats-available-' + showTimeId).text(data.availableSeats);
        }
    });
}

// Example: Periodically fetch updated available seats every 30 seconds
setInterval(function () {
    // Assuming you're using AJAX to call the server-side method and update the UI
    $.ajax({
        url: '/Admin/GetSeatsAvailable', // Replace with correct URL
        data: { showTimeId: showTimeId }, // Pass the showtime ID
        type: 'GET',
        success: function (data) {
            if (data.success) {
                // Update the available seats in the UI (you can target a specific element)
                $('#availableSeats').text(data.availableSeats);
            }
        }
    });
}, 30000); // Update every 30 seconds

// Call the function every 30 seconds
setInterval(function () {
    updateSeatsAvailable();
}, 30000); // 30,000 ms = 30 seconds

function updateSeatsAvailable() {
    // Send an AJAX request to the server to update and get the available seats count
    $.ajax({
        url: '@Url.Action("GetSeatsAvailable", "Admin")', // The server-side action to handle the update
        type: 'GET',
        data: {
            showTimeId: @Model.ShowTimeId // Send the ShowTimeId or other necessary data
        },
        success: function (response) {
            if (response.success) {
                // Optionally update the UI (e.g., update the available seats count)
                $('#seatsAvailable').text(response.availableSeats);
            } else {
                alert("Error updating seats.");
            }
        },
        error: function () {
            alert("Error occurred while updating seats.");
        }
    });
}
