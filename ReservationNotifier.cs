using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class ReservationNotifier : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly EmailService _emailService;

    public ReservationNotifier(IServiceProvider serviceProvider, IHubContext<NotificationHub> hubContext, EmailService emailService)
    {
        _serviceProvider = serviceProvider;
        _hubContext = hubContext;
        _emailService = emailService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<DB>();

                // Fetch reservations with eagerly loaded related data (Person, ShowTime, and Movie)
                var upcomingReservations = await dbContext.SeatReservations
                    .Include(r => r.Person)              // Include Person data
                    .Include(r => r.ShowTime)            // Include ShowTime data
                    .ThenInclude(s => s.Movie)           // Include Movie data related to ShowTime
                    .Where(r => !r.IsNotified)           // Filter out already notified reservations
                    .ToListAsync();  // Fetch the data from the database

                // Filter reservations in memory (client-side)
                var filteredReservations = upcomingReservations
                    .Where(r => r.ShowTime.ShowDate.Add(r.ShowTime.ShowTimeSpan) >= DateTime.Now &&
                                r.ShowTime.ShowDate.Add(r.ShowTime.ShowTimeSpan) <= DateTime.Now.AddHours(2))
                    .ToList();

                // Process the upcoming reservations
                foreach (var reservation in filteredReservations)
                {
                    var email = reservation.Person.Email;

                    // Safely access MovieName (in case it's null)
                    var movieName = reservation.ShowTime.Movie?.MovieName ?? "Unknown Movie";

                    var message = $@"
    <html>
    <head>
        <style>
            body {{
                font-family: Arial, sans-serif;
                color: #333;
                background-color: #f8f8f8;
                margin: 0;
                padding: 20px;
            }}
            .email-container {{
                background-color: #000000;
                color: #FFCC00;
                border-radius: 8px;
                padding: 20px;
                width: 600px;
                margin: auto;
                box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
            }}
            h3 {{
                color: #FFCC00;
            }}
            p {{
                font-size: 16px;
                line-height: 1.5;
                color: #FFCC00;
            }}
            .details {{
                margin-top: 20px;
                border-top: 2px solid #ddd;
                padding-top: 20px;
            }}
            .button {{
                background-color: #FFCC00;
                color: black;
                padding: 10px 20px;
                text-decoration: none;
                border-radius: 5px;
                margin-top: 10px;
            }}
        </style>
    </head>
    <body>
        <div class='email-container'>
            <h3>Upcoming Reservation Reminder</h3>
            <p>Dear {reservation.Person.Name},</p>
            <p>This is a friendly reminder for your upcoming reservation at our cinema:</p>

            <div class='details'>
                <p><strong>Movie:</strong> {movieName}</p>
                <p><strong>ShowTime:</strong> {reservation.ShowTime.ShowDate.ToShortDateString()} {reservation.ShowTime.ShowTimeSpan}</p>
            </div>

            <p>We look forward to seeing you at the show! If you have any questions, feel free to contact us.</p>

            <a href='https://localhost:7023/Account/Order' class='button'>View Your Reservation</a>
        </div>
    </body>
    </html>";

                    // Send SignalR notification
                    await _hubContext.Clients.User(reservation.PersonId.ToString()).SendAsync("ReceiveNotification", "You have an upcoming reservation in less than 2 hours.");

                    // Send email notification
                    await _emailService.SendEmailAsync(email, "Upcoming Reservation Reminder", message);

                    // Mark reservation as notified
                    reservation.IsNotified = true;

                    dbContext.SaveChangesAsync();
                }
                await dbContext.SaveChangesAsync();
            }

            await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken); // Check every 60 minutes
        }
    }
}
