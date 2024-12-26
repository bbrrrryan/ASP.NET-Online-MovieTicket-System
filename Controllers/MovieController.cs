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

        return View(movie);
    }

    public IActionResult MovieShowTime(int? id, string selectedDate)
    {
        if (!User.Identity.IsAuthenticated)
        {
            TempData["Info"] = "Must Be Login First";
            // Redirect to the login page if not logged in
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return RedirectToAction("Movies");
        }

        // Fetch the movie and showtimes
        var movie = db.Movies
            .Include(m => m.ShowTimes)
            .ThenInclude(s => s.Hall)
            .Include(m => m.MovieCategory)
            .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return RedirectToAction("Movies");
        }

        // Define the current date and time
        var today = DateTime.Today;
        var currentTime = DateTime.Now.TimeOfDay;

        // Parse the selected date or default to today
        var parsedSelectedDate = string.IsNullOrEmpty(selectedDate)
            ? today
            : DateTime.Parse(selectedDate);

        // Filter showtimes
        movie.ShowTimes = movie.ShowTimes
            .Where(s =>
                (s.ShowDate.Date > parsedSelectedDate) || // Future dates
                (s.ShowDate.Date == parsedSelectedDate && s.ShowTimeSpan > (parsedSelectedDate == today ? currentTime : TimeSpan.Zero))) // Current date, filter past times
            .OrderBy(s => s.ShowDate)
            .ThenBy(s => s.ShowTimeSpan)
            .ToList();

        // Pass the selected date to the view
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
            .Where(r => r.ShowTimeId == id)
            .Select(r => r.SeatId)
            .ToListAsync();

        // Prepare the seat layout
        var seatLayout = showTime.Hall.Seats
            .Select(seat => new SeatViewModel
            {
                SeatId = seat.SeatId,
                SeatRow = seat.SeatRow,
                SeatColumn = seat.SeatColumn,
                IsAvailable = !reservedSeats.Contains(seat.SeatId)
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
    public ActionResult Reserve(string seatIds, int showTimeId )
    {
        if (string.IsNullOrEmpty(seatIds))
        {
            return RedirectToAction("Movies");
        }
        var seatIdsList = JsonConvert.DeserializeObject<List<int>>(seatIds);

        int personId = GetCurrentPersonId();
        try
        {
            foreach (var seatId in seatIdsList)
            {
                var seatReservation = new SeatReservation
                {
                    SeatId = seatId,
                    ShowTimeId = showTimeId,
                    PersonId = personId,
                    ReservationDate = DateTime.Now
                };

                // Save the reservation
                db.SeatReservations.Add(seatReservation);
            }

            db.SaveChanges();
            TempData["Info"] = "Successfully Make a Reservation";
            return RedirectToAction("Movies"); // Redirect to confirmation page after successful reservation
        }
        catch (InvalidOperationException) 
        {
            TempData["Info"] = "Please log in to continue.";
            return RedirectToAction("Login", "Account");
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
