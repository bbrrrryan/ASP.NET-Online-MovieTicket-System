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

                // Fetch reservations happening in the next 2 hours
                var upcomingReservations = dbContext.SeatReservations
                    .Include(r => r.Person)
                    .Include(r => r.ShowTime)
                    .Where(r => !r.IsReservation)  // Filter out already notified reservations
                    .AsEnumerable()  // Switch to client-side evaluation
                    .Where(r => r.ShowTime.ShowDate.Add(r.ShowTime.ShowTimeSpan) >= DateTime.Now &&
                                r.ShowTime.ShowDate.Add(r.ShowTime.ShowTimeSpan) <= DateTime.Now.AddHours(2))
                    .ToList();

                foreach (var reservation in upcomingReservations)
                {
                    var email = reservation.Person.Email;
                    var message = $@"
                        <h3>Upcoming Reservation Reminder</h3>
                        <p>Dear {reservation.Person.Name},</p>
                        <p>This is a reminder for your upcoming reservation:</p>
                        <ul>
                            <li><strong>Seat ID:</strong> {reservation.SeatId}</li>
                            <li><strong>ShowTime:</strong> {reservation.ShowTime.ShowDate.ToShortDateString()} {reservation.ShowTime.ShowTimeSpan}</li>
                        </ul>
                        <p>Thank you for choosing our service!</p>";

                    // Send SignalR notification
                    await _hubContext.Clients.User(reservation.PersonId.ToString()).SendAsync("ReceiveNotification", "You have an upcoming reservation in less than 2 hours.");

                    // Send email notification
                    await _emailService.SendEmailAsync(email, "Upcoming Reservation Reminder", message);

                    // Mark reservation as notified
                    reservation.IsReservation = true;
                }

                await dbContext.SaveChangesAsync();
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Check every 30 minutes
        }
    }
}
