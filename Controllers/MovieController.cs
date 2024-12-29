using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Stripe;

namespace Demo.Controllers;

public class MovieController : Controller
    
{
    private readonly DB db;
    public MovieController(DB db)
    {
        this.db = db;
    }


    public IActionResult Movies(string categoryName = "All")
    {
        var categories = db.MovieCategories.ToList();
        IQueryable<Movie> moviesQuery = db.Movies.Include(m => m.MovieCategory);

        if (categoryName != "All")
        {
            moviesQuery = moviesQuery.Where(m => m.MovieCategory.Name == categoryName);
        }

        moviesQuery = moviesQuery.OrderByDescending(m => m.ReleaseDate);
        var movies = moviesQuery.ToList();

        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = categoryName;

        // If it's an AJAX request, return only the movie list partial view
        if (Request.IsAjax())
        {
            return PartialView("_MovieList", movies);
        }

        return View(movies);
    }

    public IActionResult MovieInfo(int? id)
    {
        if (id == null)
        {
           return RedirectToAction("Movies");
        }
        var movie =db.Movies
                     .Include(m => m.MovieCategory)
                     .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
           return RedirectToAction("Movies");
        }

        int? userRating = HttpContext.Session.GetInt32($"UserRating_{id}");
        ViewBag.UserRating = userRating;

        return View(movie);
    }

    [HttpPost]
    public IActionResult RateMovie(int movieId, double rating)
    {
        var movie = db.Movies.FirstOrDefault(m => m.MovieId == movieId);
        if (movie == null || rating < 1 || rating > 5)
        {
            return NotFound();
        }


        HttpContext.Session.SetInt32($"UserRating_{movieId}", (int)rating);
        decimal decimalRating = (decimal)rating;
        // Update movie's rating logic
        movie.RatingCount++;
        movie.AverageRating = ((movie.AverageRating * (movie.RatingCount - 1)) + decimalRating) / movie.RatingCount;

        db.SaveChanges();

        TempData["Info"] = "Thank for you rating.";
        return RedirectToAction("MovieInfo", "Movie", new { id = movieId });
    }



    public IActionResult MovieShowTime(int? id, string selectedDate)
    {
        if (!User.Identity.IsAuthenticated)
        {
            TempData["Info"] = "Must Be Login First";
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return RedirectToAction("Movies");
        }

        var movie = db.Movies
            .Include(m => m.ShowTimes)
            .ThenInclude(s => s.Hall)
            .Include(m => m.MovieCategory)
            .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return RedirectToAction("Movies");
        }

        var today = DateTime.Today;
        var currentTime = DateTime.Now.TimeOfDay;

        // Parse the selected date or use today if not provided
        var parsedSelectedDate = string.IsNullOrEmpty(selectedDate)
            ? today
            : DateTime.Parse(selectedDate);

        // Filter showtimes based on the logic
        var filteredShowTimes = movie.ShowTimes
            .Where(s =>
                (s.ShowDate.Date > today) || // Future dates
                (s.ShowDate.Date == today && s.ShowTimeSpan > currentTime)) // Today and future times
            .OrderBy(s => s.ShowDate)
            .ThenBy(s => s.ShowTimeSpan)
            .ToList();

        // If no valid showtimes are found, pick the next available showtime
        if (!filteredShowTimes.Any())
        {
            var nextAvailableShowDate = movie.ShowTimes
                .Where(s => s.ShowDate.Date > parsedSelectedDate)
                .OrderBy(s => s.ShowDate)
                .FirstOrDefault()?.ShowDate.Date;

            if (nextAvailableShowDate != null)
            {
                filteredShowTimes = movie.ShowTimes
                    .Where(s => s.ShowDate.Date == nextAvailableShowDate)
                    .OrderBy(s => s.ShowDate)
                    .ThenBy(s => s.ShowTimeSpan)
                    .ToList();

                parsedSelectedDate = nextAvailableShowDate.Value;
            }
        }

        // Update the movie's showtimes
        movie.ShowTimes = filteredShowTimes;

        // Update the ViewBag for the selected date
        ViewBag.SelectedDate = parsedSelectedDate;

        if (Request.IsAjax())
        {
            return PartialView("_ShowTimeList", movie);
        }

        return View(movie);
    }


    public async Task<IActionResult> MovieSeat(int? id)
    {
        // Get the showtime details
        var showTime = await db.ShowTimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Include(s => s.Hall.Seats)
            .FirstOrDefaultAsync(s => s.ShowTimeId == id);

        if (showTime == null)
        {
            return NotFound();
        }

        // Get reserved seats for the selected showtime
        var reservedSeats = await db.SeatReservations
                            .Where(r => r.ShowTimeId == id && r.IsReservation)
                            .Select(r => r.SeatId)
                            .ToListAsync();

        int personId = GetCurrentPersonId();
        var pendingPaymentSeats = await db.SnackOrders
                                   .Where(so => so.PersonId == personId && !so.Paid)
                                   .Join(db.Tickets,
                                         so => so.TicketId,
                                         t => t.TicketId,
                                         (so, t) => new { so, t })
                                   .Join(db.SeatReservations,
                                         combined => combined.t.TicketId,
                                         sr => sr.TicketId,
                                         (combined, sr) => new { combined.so, combined.t, sr })
                                   .Select(result => result.sr.SeatId)
                                   .ToListAsync();

        // Prepare the seat layout
        var seatLayout = showTime.Hall.Seats
            .Select(seat => new SeatViewModel
            {
                SeatId = seat.SeatId,
                SeatRow = seat.SeatRow,
                SeatColumn = seat.SeatColumn,
                IsAvailable = !reservedSeats.Contains(seat.SeatId),
                IsPendingPayment = !pendingPaymentSeats.Contains(seat.SeatId),
                IsUnderMaintenance = !seat.IsAvailable
            })
            .OrderBy(s => s.SeatRow)
            .ThenBy(s => s.SeatColumn)
            .ToList();

        return View(new SeatSelectionVM
        {
            ShowTime = showTime,
            SeatLayout = seatLayout
        });
    }


    [HttpPost]
    public ActionResult Reserve(string seatIds, int showTimeId)
    {
        try
        {
            if (string.IsNullOrEmpty(seatIds))
            {
                TempData["Info"] = "No seats selected for reservation.";
                return RedirectToAction("Movies");
            }

            var seatIdsList = JsonConvert.DeserializeObject<List<int>>(seatIds);
            if (seatIdsList == null || !seatIdsList.Any())
            {
                TempData["Info"] = "Invalid seat selection.";
                return RedirectToAction("Movies");
            }

            int personId = GetCurrentPersonId();

            if (personId == 0)
            {
                TempData["Info"] = "Must Be Logged In First.";
                return RedirectToAction("Login", "Account");
            }

            var snackOrder = db.SnackOrders
                           .FirstOrDefault(so => so.PersonId == personId && so.Paid == false);

            if (snackOrder != null)
            {
                TempData["Info"] = "You have order pending to payment pls do payment first";
                return RedirectToAction("Order", "CheckOut");
            }

            var showTime = db.ShowTimes.Include(s => s.Movie).FirstOrDefault(s => s.ShowTimeId == showTimeId);  

            if (showTime == null)
            {
                TempData["info"] = "Invalid Show Time";
                return RedirectToAction("Movies");
            }
            //Get Movie Price
            decimal moviePrice = showTime.Movie.Price;

            //Get Total Price
            decimal totalPrice =  moviePrice * seatIdsList.Count;

            // Generate a new TicketId
            string newTicketId = $"T{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            // Create the Ticket
            var ticket = new Ticket
            {
                TicketId = newTicketId,
                PersonId = personId,
                TicketPrice = moviePrice,
                TotalPrice = totalPrice,
                IsPayment = false
            };

            db.Tickets.Add(ticket);

            // Track the next numeric value for ReservationId locally
            var lastReservation = db.SeatReservations
                .OrderByDescending(r => r.ReservationId)
                .FirstOrDefault();

            int lastIdNumeric = lastReservation != null
                ? int.Parse(lastReservation.ReservationId.Substring(1))
                : 0;

            var newReservations = new List<SeatReservation>();

            foreach (var seatId in seatIdsList)
            {
                // Check if the seat is already reserved for the showtime
                if (db.SeatReservations.Any(r => r.SeatId == seatId && r.ShowTimeId == showTimeId))
                {
                    TempData["Info"] = "One or more selected seats are already reserved.";
                    return RedirectToAction("Movies");
                }

                // Generate a unique ReservationId
                lastIdNumeric++;
                var reservationId = $"R{lastIdNumeric:D3}";

                // Create a new SeatReservation linked to the Ticket
                var seatReservation = new SeatReservation
                {
                    ReservationId = reservationId,
                    SeatId = seatId,
                    ShowTimeId = showTimeId,
                    PersonId = personId,
                    IsReservation = false,
                    ReservationDate = DateTime.Now,
                    TicketId = newTicketId 
                };

                newReservations.Add(seatReservation);
            }

            // Save all reservations and the ticket in one transaction
            db.SeatReservations.AddRange(newReservations);
            db.SaveChanges();

            TempData["Info"] = "Successfully made a reservation.";
            return RedirectToAction("Index","Checkout");
        }
        catch (InvalidOperationException ex)
        {
            TempData["Info"] = $"An error occurred while processing your reservation: {ex.Message}";
            return RedirectToAction("Movies");
        }
        catch (Exception ex)
        {
            TempData["Info"] = $"An unexpected error occurred: {ex.Message}";
            return RedirectToAction("Movies");
        }
    }


    private int GetCurrentPersonId()
    {
        var personId = HttpContext.Session.GetInt32("PersonId");
        if (personId.HasValue)
        {
            return personId.Value;
        }

        // If session does not contain PersonId, handle the case (e.g., redirect to login)
        throw new InvalidOperationException("PersonId is not available. Please log in.");
    }

}
  