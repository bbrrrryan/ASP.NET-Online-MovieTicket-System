using System.Text.RegularExpressions;
using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;

    public AdminController(DB db, IWebHostEnvironment en, Helper hp)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
    }

    // GET: Home/Index
    public IActionResult Index()
    {
        return RedirectToAction("HallManagement");
    }

    public IActionResult HallManagement(string? name, string? sort, string? dir, int page = 1)
    {
        TempData["Info"] = "Welcome to Hall Management. Manage your halls here.";

        // Searching
        ViewBag.Name = name = name?.Trim() ?? "";

        var searched = db.Halls.Where(h => h.Name.Contains(name));

        // Sorting
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Hall, object> sortFunction = sort switch
        {
            "Id" => h => h.HallId,
            "Name" => h => h.Name,
            "Seats" => h => h.NumberOfSeats,
            _ => h => h.HallId // Default sorting by HallId
        };

        var sortedHalls = dir == "des"
            ? searched.OrderByDescending(sortFunction)
            : searched.OrderBy(sortFunction);

        // Pagination
        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var paginatedHalls = sortedHalls.ToPagedList(page, 10);

        if (page > paginatedHalls.PageCount && paginatedHalls.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, page = paginatedHalls.PageCount });
        }

        // Fetch Hall Availability
        var currentDateTime = DateTime.Now;
        var showtimes = db.ShowTimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Where(s => s.ShowDate == currentDateTime.Date)
            .ToList();

        var hallAvailability = new List<HallAvailabilityVM>();
        var halls = db.Halls.ToList();

        foreach (var hall in halls)
        {
            var currentShowtime = showtimes.FirstOrDefault(st =>
            {
                var movieDuration = ParseMovieDuration(st.Movie.Duration);
                if (movieDuration == null) return false;

                var showEndTime = st.ShowTimeSpan + movieDuration.Value;
                return st.HallId == hall.HallId &&
                       currentDateTime.TimeOfDay >= st.ShowTimeSpan &&
                       currentDateTime.TimeOfDay <= showEndTime;
            });

            hallAvailability.Add(new HallAvailabilityVM
            {
                HallId = hall.HallId,
                HallName = hall.Name,
                IsAvailable = currentShowtime == null,
                CurrentMovie = currentShowtime?.Movie?.MovieName
            });
        }

        // Prepare ViewModel
        var model = new HallInsertVM
        {
            Halls = paginatedHalls
        };

        // Return the full page or partial for AJAX
        if (Request.IsAjax())
        {
            return PartialView("Hall/_HallsTablePartial", model);
        }

        // Combine both hall availability and hall management data into the view model
        ViewBag.HallAvailability = hallAvailability;
        return View("Hall/HallManagement", model);
    }


    [HttpPost]
    public IActionResult HallAdd(HallInsertVM vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Create a new Hall entity based on the ViewModel
                var newHall = new Hall
                {
                    Name = vm.HallName,
                    NumberOfSeats = vm.NumberOfSeats
                };

                // Add the new Hall to the database
                db.Halls.Add(newHall);
                db.SaveChanges();

                // Generate seats for the new hall
                GenerateSeatsForHall(newHall);

                // Provide feedback to the user
                TempData["Info"] = "Hall and seats added successfully.";
                return RedirectToAction("HallManagement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // Log the error
                TempData["Error"] = "An error occurred while adding the hall. Please try again.";
            }
        }

        // If ModelState is invalid or an error occurred, reload the halls for the view
        var halls = db.Halls.OrderBy(h => h.HallId).ToPagedList(1, 10); // Default to page 1
        vm.Halls = halls;

        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage); // Log validation errors to the console
            }
            TempData["Info"] = "Hall add error. Please check input values.";
        }

        return View("Hall/HallManagement", vm);
    }

    // Seat generation logic with 10 columns per row
    private void GenerateSeatsForHall(Hall hall)
    {
        int totalSeats = hall.NumberOfSeats;
        int rows = (int)Math.Ceiling((double)totalSeats / 10); // Calculate rows based on 10 seats per row
        int columns = 10; // Fixed to 10 columns per row

        var seats = new List<Seat>();

        for (int row = 1; row <= rows; row++)
        {
            for (int column = 1; column <= columns; column++)
            {
                if (seats.Count >= totalSeats)
                    break;

                seats.Add(new Seat
                {
                    HallId = hall.HallId,
                    SeatRow = row,
                    SeatColumn = column,
                    IsAvailable = true // Mark seats as available initially
                });
            }
        }

        // Save generated seats to the database
        db.Seats.AddRange(seats);
        db.SaveChanges();
    }

    public IActionResult HallUpdate(int id)
    {
        TempData["Info"] = "Edit halls here.";

        var hall = db.Halls.Find(id);
        if (hall == null)
        {
            return NotFound();
        }

        var hallVM = new HallUpdateVM
        {
            HallId = hall.HallId,
            HallName = hall.Name,
            NumberOfSeats = hall.NumberOfSeats
        };

        return View("Hall/HallUpdate", hallVM);
    }

    [HttpPost]
    public IActionResult HallUpdate(HallUpdateVM vm)
    {
        TempData["Info"] = "Update your halls here.";

        var hall = db.Halls.Find(vm.HallId);

        if (hall == null)
        {
            return RedirectToAction("HallManagement");
        }

        if (ModelState.IsValid)
        {
            // Update hall details
            int oldSeatCount = hall.NumberOfSeats;
            hall.Name = vm.HallName;
            hall.NumberOfSeats = vm.NumberOfSeats;

            // Save changes to the hall first
            db.SaveChanges();

            // Adjust the seats based on the updated number of seats
            AdjustSeatsForHall(hall, oldSeatCount);

            TempData["Info"] = "Hall updated successfully.";
            return RedirectToAction("HallManagement");
        }

        // If validation fails, return to the update view
        return View("Hall/HallUpdate", vm);
    }

    private void AdjustSeatsForHall(Hall hall, int oldSeatCount)
    {
        int newSeatCount = hall.NumberOfSeats;
        int rows = (int)Math.Ceiling(Math.Sqrt(newSeatCount));
        int columns = rows; // Assuming square layout for simplicity

        var existingSeats = db.Seats.Where(s => s.HallId == hall.HallId).ToList();

        if (newSeatCount > oldSeatCount)
        {
            // Add new seats if necessary
            int additionalSeats = newSeatCount - oldSeatCount;
            var newSeats = new List<Seat>();

            for (int i = 0; i < additionalSeats; i++)
            {
                int row = (i + oldSeatCount) / columns + 1;
                int column = (i + oldSeatCount) % columns + 1;

                newSeats.Add(new Seat
                {
                    HallId = hall.HallId,
                    SeatRow = row,
                    SeatColumn = column,
                    IsAvailable = true
                });
            }

            db.Seats.AddRange(newSeats);
        }
        else if (newSeatCount < oldSeatCount)
        {
            // Remove seats if necessary
            var seatsToRemove = existingSeats.Skip(newSeatCount).ToList();
            db.Seats.RemoveRange(seatsToRemove);
        }

        db.SaveChanges();
    }

    [HttpPost]
    public IActionResult HallDelete(int? id)
    {
        var hall = db.Halls.Find(id);

        if (hall != null)
        {
            // Check if there are any seat reservations associated with this hall
            var seatReservations = db.SeatReservations
                .Any(sr => sr.Seat.HallId == hall.HallId);

            if (seatReservations)
            {
                TempData["Info"] = "Cannot delete the hall because it has existing seat reservations.";
                return RedirectToAction("HallManagement");
            }

            // No seat reservations, proceed with deletion
            var seatsToDelete = db.Seats.Where(s => s.HallId == hall.HallId).ToList();
            db.Seats.RemoveRange(seatsToDelete);

            db.Halls.Remove(hall);
            db.SaveChanges();

            TempData["Info"] = "Hall and its seats deleted successfully.";
        }

        return RedirectToAction("HallManagement");
    }


    public IActionResult HallAvailability()
    {
        var currentDateTime = DateTime.Now;

        // Get all showtimes for today
        var showtimes = db.ShowTimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Where(s => s.ShowDate == currentDateTime.Date)
            .ToList();

        var hallAvailability = new List<HallAvailabilityVM>();

        var halls = db.Halls.ToList();

        foreach (var hall in halls)
        {
            // Find if the hall is currently showing a movie
            var currentShowtime = showtimes.FirstOrDefault(st =>
            {
                var movieDuration = ParseMovieDuration(st.Movie.Duration); // Convert string to TimeSpan
                if (movieDuration == null) return false;

                var showEndTime = st.ShowTimeSpan + movieDuration.Value;
                return st.HallId == hall.HallId &&
                       currentDateTime.TimeOfDay >= st.ShowTimeSpan &&
                       currentDateTime.TimeOfDay <= showEndTime;
            });

            hallAvailability.Add(new HallAvailabilityVM
            {
                HallId = hall.HallId,
                HallName = hall.Name,
                IsAvailable = currentShowtime == null,
                CurrentMovie = currentShowtime?.Movie?.MovieName // Store the current movie name
            });
        }

        // Pass hall availability data to the view
        return View("Hall/HallAvailability", hallAvailability); // Full page load for non-AJAX requests
    }

    // Helper method to parse movie duration string to TimeSpan
    private TimeSpan? ParseMovieDuration(string duration)
    {
        if (string.IsNullOrWhiteSpace(duration)) return null;

        // Use regex to extract hours and minutes
        var regex = new Regex(@"(\d+)\s*Hour[s]?\s*(\d+)?\s*Min[s]?");
        var match = regex.Match(duration);

        if (match.Success)
        {
            int hours = int.Parse(match.Groups[1].Value);
            int minutes = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;
            return new TimeSpan(hours, minutes, 0);
        }

        return null; // Return null if parsing fails
    }




    public IActionResult ShowTimeManagement(string? name, string? sort, string? dir, DateTime? startDate, DateTime? endDate, int page = 1)
    {
        // (1) Searching ------------------------
        ViewBag.Name = name = name?.Trim() ?? "";
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;

        var searchedShowTimes = db.ShowTimes
                                   .Include(s => s.Movie) // Include related entities if needed
                                   .Include(s => s.Hall)
                                   .Where(s =>
                                       (string.IsNullOrEmpty(name) ||
                                       s.Movie.MovieName.Contains(name) ||
                                       s.Hall.Name.Contains(name)) &&
                                       (!startDate.HasValue || s.ShowDate >= startDate.Value) &&
                                       (!endDate.HasValue || s.ShowDate <= endDate.Value)
                                   );

        // (2) Sorting --------------------------
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<ShowTime, object> sortFunction = sort switch
        {
            "Id" => s => s.ShowTimeId,
            "Movie" => s => s.Movie.MovieName,
            "Hall" => s => s.Hall.Name,
            "ShowDate" => s => s.ShowDate,
            "ShowTime" => s => s.ShowTimeSpan,
            "Seats" => s => s.SeatsAvailable,
            _ => s => s.ShowTimeId // Default sorting by ShowTimeId
        };

        var sortedShowTimes = dir == "des"
            ? searchedShowTimes.OrderByDescending(sortFunction)
            : searchedShowTimes.OrderBy(sortFunction);

        // (3) Pagination -----------------------
        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, startDate, endDate, page = 1 });
        }

        var paginatedShowTimes = sortedShowTimes.ToPagedList(page, 10);

        if (page > paginatedShowTimes.PageCount && paginatedShowTimes.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, startDate, endDate, page = paginatedShowTimes.PageCount });
        }

        // (4) Preparing the ViewModel ----------
        var model = new ShowTimeManagementVM
        {
            ShowTimes = paginatedShowTimes
        };

        // (5) AJAX Support ---------------------
        if (Request.IsAjax())
        {
            return PartialView("ShowTime/_ShowTimeTablePartial", model); // Only return the updated partial
        }

        return View("ShowTime/ShowTimeManagement", model); // Full page load for non-AJAX requests
    }


    public IActionResult ShowTimeAdd()
    {
        // Fetch data from the database
        var movies = db.Movies.ToList();
        var halls = db.Halls.ToList();

        // Map entities to SelectList
        var movieSelectList = movies.Select(m => new SelectListItem
        {
            Value = m.MovieId.ToString(),
            Text = m.MovieName
        }).ToList();

        var hallSelectList = halls.Select(h => new SelectListItem
        {
            Value = h.HallId.ToString(),
            Text = h.Name
        }).ToList();

        // Create and populate ViewModel
        var viewModel = new ShowTimeInsertVM
        {
            Movies = movieSelectList,
            Halls = hallSelectList
        };

        return View("ShowTime/ShowTimeAdd", viewModel);
    }

    [HttpPost]
    public IActionResult ShowTimeAdd(ShowTimeInsertVM vm)
    {
        if (vm.ShowTimes == null || !vm.ShowTimes.Any())
        {
            TempData["Info"] = "Please add at least one showtime.";
            return RedirectToAction("ShowTimeAdd");
        }

        foreach (var showtime in vm.ShowTimes)
        {
            // Check if the showtime is between 1 AM and 10 AM
            if (showtime.ShowTimeSpan.Hours >= 1 && showtime.ShowTimeSpan.Hours < 10)
            {
                TempData["Info"] = "Showtime cannot be between 1 AM and 10 AM.";
                return RedirectToAction("ShowTimeAdd");
            }

            // Validate selected hall
            var selectedHall = db.Halls.FirstOrDefault(h => h.HallId == showtime.HallId);
            if (selectedHall == null)
            {
                TempData["Info"] = "Invalid Hall selected.";
                return RedirectToAction("ShowTimeAdd");
            }

            // Validate seats available
            if (showtime.SeatsAvailable > selectedHall.NumberOfSeats)
            {
                TempData["Info"] = $"Seats available cannot exceed {selectedHall.NumberOfSeats} for Hall {selectedHall.Name}.";
                return RedirectToAction("ShowTimeAdd");
            }

            // Parse the Movie duration (e.g., "2 Hour 25 Min" -> TimeSpan)
            var movie = db.Movies.FirstOrDefault(m => m.MovieId == showtime.MovieId);
            if (movie == null)
            {
                TempData["Info"] = "Invalid movie selected.";
                return RedirectToAction("ShowTimeAdd");
            }

            var movieDuration = ParseMovieDuration(movie.Duration);
            if (!movieDuration.HasValue)
            {
                TempData["Info"] = "Invalid movie duration format.";
                return RedirectToAction("ShowTimeAdd");
            }

            // Fetch relevant showtimes for the selected hall and date
            var showtimesForHallAndDate = db.ShowTimes
                .Where(st => st.HallId == showtime.HallId && st.ShowDate == showtime.ShowDate)
                .ToList(); // Fetch data into memory

            // Check for time clash in the selected hall
            var conflictingShowtime = showtimesForHallAndDate
                .FirstOrDefault(st =>
                    (st.ShowTimeSpan <= showtime.ShowTimeSpan && st.ShowTimeSpan.Add(movieDuration.Value) > showtime.ShowTimeSpan) ||
                    (showtime.ShowTimeSpan <= st.ShowTimeSpan && showtime.ShowTimeSpan.Add(movieDuration.Value) > st.ShowTimeSpan)
                );

            if (conflictingShowtime != null)
            {
                TempData["Info"] = $"The selected time for the movie in Hall {selectedHall.Name} clashes with an existing showtime.";
                return RedirectToAction("ShowTimeAdd");
            }

            // Create new showtime record
            var newShowTime = new ShowTime
            {
                MovieId = showtime.MovieId,
                HallId = showtime.HallId,
                ShowDate = showtime.ShowDate,
                ShowTimeSpan = showtime.ShowTimeSpan,
                SeatsAvailable = showtime.SeatsAvailable
            };

            db.ShowTimes.Add(newShowTime);
        }

        db.SaveChanges();
        TempData["Info"] = "Showtimes added successfully.";
        return RedirectToAction("ShowTimeManagement");
    }




    private void MarkSeatsAsAvailable(Hall selectedHall, int seatsAvailable)
    {
        // Get the first `seatsAvailable` seats for this hall
        var seats = db.Seats.Where(s => s.HallId == selectedHall.HallId)
                            .OrderBy(s => s.SeatRow)
                            .ThenBy(s => s.SeatColumn)  // Ensures seats are ordered
                            .Take(seatsAvailable)
                            .ToList();

        // Mark those seats as available
        foreach (var seat in seats)
        {
            seat.IsAvailable = true;
        }

        // Ensure the remaining seats are marked as unavailable
        var remainingSeats = db.Seats.Where(s => s.HallId == selectedHall.HallId)
                                     .OrderBy(s => s.SeatRow)
                                     .ThenBy(s => s.SeatColumn)
                                     .Skip(seatsAvailable)
                                     .ToList();

        foreach (var seat in remainingSeats)
        {
            seat.IsAvailable = false;
        }

        db.SaveChanges();
    }

    public IActionResult ShowTimeUpdate(int id)
    {
        TempData["Info"] = "Edit showtimes here.";

        // Fetch the showtime by ID
        var showTime = db.ShowTimes.FirstOrDefault(s => s.ShowTimeId == id);

        if (showTime == null)
        {
            TempData["Error"] = "Showtime not found.";
            return RedirectToAction("ShowTimeManagement");
        }

        // Fetch data for dropdowns
        var movies = db.Movies.ToList();
        var halls = db.Halls.ToList();

        // Create the ViewModel and populate dropdown lists
        var viewModel = new ShowTimeInsertVM
        {
            ShowTimeId = showTime.ShowTimeId,
            MovieId = showTime.MovieId,
            HallId = showTime.HallId,
            ShowDate = showTime.ShowDate,
            ShowTimeSpan = showTime.ShowTimeSpan,
            SeatsAvailable = showTime.SeatsAvailable,

            Movies = movies.Select(m => new SelectListItem
            {
                Value = m.MovieId.ToString(),
                Text = m.MovieName
            }).ToList(),

            Halls = halls.Select(h => new SelectListItem
            {
                Value = h.HallId.ToString(),
                Text = h.Name
            }).ToList()
        };

        return View("ShowTime/ShowTimeUpdate", viewModel);
    }

    [HttpPost]
    public IActionResult ShowTimeUpdate(ShowTimeInsertVM vm)
    {
        TempData["Info"] = "Update your showtimes here.";

        // Validate ShowTimeSpan (1 AM to 10 AM should not be allowed)
        if (vm.ShowTimeSpan.Hours >= 1 && vm.ShowTimeSpan.Hours < 10)
        {
            ModelState.AddModelError("ShowTimeSpan", "Showtime cannot be between 1 AM and 10 AM.");
        }

        var selectedHall = db.Halls.FirstOrDefault(h => h.HallId == vm.HallId);

        if (selectedHall != null)
        {
            // Ensure SeatsAvailable does not exceed the hall's number of seats
            if (vm.SeatsAvailable > selectedHall.NumberOfSeats)
            {
                ModelState.AddModelError("SeatsAvailable", $"Seats available cannot exceed the number of seats ({selectedHall.NumberOfSeats}) in the selected hall.");
                vm.SeatsAvailable = selectedHall.NumberOfSeats; // Default to the hall's number of seats
            }
        }
        else
        {
            ModelState.AddModelError("HallId", "The selected hall is invalid.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Fetch the existing showtime record
                var showTime = db.ShowTimes.FirstOrDefault(s => s.ShowTimeId == vm.ShowTimeId);

                if (showTime == null)
                {
                    TempData["Error"] = "Showtime not found.";
                    return RedirectToAction("ShowTimeManagement");
                }

                // Update the showtime fields
                showTime.MovieId = vm.MovieId;
                showTime.HallId = vm.HallId;
                showTime.ShowDate = vm.ShowDate;
                showTime.ShowTimeSpan = vm.ShowTimeSpan;
                showTime.SeatsAvailable = vm.SeatsAvailable;

                db.SaveChanges();

                // Mark the appropriate number of seats as available, and others as unavailable
                MarkSeatsAvailabilityForShowtime(showTime.HallId, vm.SeatsAvailable);

                TempData["Info"] = "Showtime updated successfully.";
                return RedirectToAction("ShowTimeManagement");
            }
            catch (Exception ex)
            {
                // Log the exception and display an error
                TempData["Error"] = "An error occurred while updating the showtime. Please try again.";
            }
        }

        // Re-populate dropdown lists in case of validation failure
        var movies = db.Movies.ToList();
        var halls = db.Halls.ToList();

        vm.Movies = movies.Select(m => new SelectListItem
        {
            Value = m.MovieId.ToString(),
            Text = m.MovieName
        }).ToList();

        vm.Halls = halls.Select(h => new SelectListItem
        {
            Value = h.HallId.ToString(),
            Text = h.Name
        }).ToList();

        return View("ShowTime/ShowTimeUpdate", vm);
    }

    private void MarkSeatsAvailabilityForShowtime(int hallId, int seatsAvailable)
    {
        var seats = db.Seats.Where(s => s.HallId == hallId)
                            .OrderBy(s => s.SeatRow)
                            .ThenBy(s => s.SeatColumn)
                            .ToList();

        // Mark first 'seatsAvailable' seats as available
        for (int i = 0; i < seatsAvailable; i++)
        {
            seats[i].IsAvailable = true;
        }

        // Mark remaining seats as unavailable
        for (int i = seatsAvailable; i < seats.Count; i++)
        {
            seats[i].IsAvailable = false;
        }

        db.SaveChanges();
    }

    [HttpPost]
    public IActionResult ShowTimeDelete(int id)
    {
        try
        {
            // Find the showtime record by ID
            var showTime = db.ShowTimes
                .Include(st => st.SeatReservations)  // Make sure to load seat reservations
                .FirstOrDefault(st => st.ShowTimeId == id);

            if (showTime == null)
            {
                TempData["Info"] = "Showtime not found.";
                return RedirectToAction("ShowTimeManagement");
            }

            // Check if there are any seat reservations associated with this showtime
            if (showTime.SeatReservations.Any())
            {
                TempData["Info"] = "Cannot delete the showtime because there are existing seat reservations.";
                return RedirectToAction("ShowTimeManagement");
            }

            // Mark all seats as available for the hall
            MarkAllSeatsAsAvailable(showTime.HallId);

            // Remove the showtime record
            db.ShowTimes.Remove(showTime);
            db.SaveChanges();

            TempData["Info"] = "Showtime deleted successfully.";
        }
        catch (Exception ex)
        {
            // Log the exception if necessary
            TempData["Info"] = "An error occurred while deleting the showtime. Please try again.";
        }

        return RedirectToAction("ShowTimeManagement");
    }


    private void MarkAllSeatsAsAvailable(int hallId)
    {
        var seats = db.Seats.Where(s => s.HallId == hallId).ToList();

        // Mark all seats as available
        foreach (var seat in seats)
        {
            seat.IsAvailable = true;
        }

        db.SaveChanges();
    }


    public IActionResult ShowTimeDetails(int hallId)
    {
        // Validate hallId
        if (hallId <= 0)
        {
            return NotFound("Invalid hall ID.");
        }

        // Get the current date and time
        var currentDateTime = DateTime.Now;

        // Fetch the showtime details for the given hallId at the current time
        var showtimes = db.ShowTimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Where(s =>
                s.HallId == hallId &&
                s.ShowDate.Date == currentDateTime.Date // Fetch all showtimes for today
            )
            .AsEnumerable() // Move to client-side evaluation after this point
            .FirstOrDefault(s =>
                currentDateTime.TimeOfDay >= s.ShowTimeSpan &&
                currentDateTime.TimeOfDay <= s.ShowTimeSpan + TimeSpan.Parse(s.Movie.Duration)
            );

        // If no matching showtime found, return NotFound
        if (showtimes == null)
        {
            return NotFound("No showtime found for this hall at the current time.");
        }

        // Return the showtime details view with the showtime object
        return View(showtimes);
    }

    [HttpGet]
    public IActionResult SeatManagement(int hallId)
    {
        TempData["Info"] = "Welcome to Seat Management. Manage your seats here.";

        // Fetch the hall based on hallId
        var hall = db.Halls.FirstOrDefault(h => h.HallId == hallId);

        if (hall == null)
        {
            TempData["Error"] = "Hall not found.";
            return RedirectToAction("HallManagement"); // Adjust redirection as needed
        }

        // Fetch all seats for the given hall
        var seats = db.Seats.Where(s => s.HallId == hallId).ToList();

        // If no seats are found, display an error message
        if (seats == null || seats.Count == 0)
        {
            TempData["Error"] = "No seats found for this hall.";
            return RedirectToAction("HallManagement"); // Adjust redirection as needed
        }

        // Map seats to SeatViewModel with additional null checks
        var seatLayout = seats?.Select(s => new SeatViewModel
        {
            SeatId = s.SeatId,
            SeatRow = s.SeatRow,
            SeatColumn = s.SeatColumn,
            IsAvailable = s.IsAvailable
        }).ToList();

        // Ensure seatLayout is not null before assigning to the view model
        seatLayout = seatLayout ?? new List<SeatViewModel>();

        var viewModel = new SeatSelectionVM
        {
            SeatLayout = seatLayout
        };

        // Return the view with the seat layout
        return View("Seat/SeatManagement", viewModel);
    }



    [HttpPost]
    public IActionResult UpdateSeatAvailability(int showTimeId, List<SeatViewModel> seats)
    {
        var showTime = db.ShowTimes.FirstOrDefault(s => s.ShowTimeId == showTimeId);
        if (showTime == null)
        {
            TempData["Error"] = "Showtime not found.";
            return RedirectToAction("ShowTimeManagement");
        }

        // Update seat availability
        foreach (var seat in seats)
        {
            var existingSeat = db.Seats.FirstOrDefault(s => s.SeatId == seat.SeatId);
            if (existingSeat != null)
            {
                existingSeat.IsAvailable = seat.IsAvailable;
            }
        }

        // Recalculate available seats for the showtime
        int availableSeats = db.Seats.Count(s => s.HallId == showTime.HallId && s.IsAvailable);

        // Update SeatsAvailable in ShowTime
        showTime.SeatsAvailable = availableSeats;

        db.SaveChanges();

        TempData["Info"] = "Seat availability updated successfully.";
        return RedirectToAction("SeatManagement", new { hallId = showTime.HallId, showTimeId });
    }

    [HttpPost]
    public JsonResult UpdateIndividualSeatAvailability(int seatId, bool isAvailable)
    {
        var seat = db.Seats.FirstOrDefault(s => s.SeatId == seatId);
        if (seat == null)
        {
            return Json(new { success = false, message = "Seat not found" });
        }

        // Get the current state of the seat before updating
        bool previousAvailability = seat.IsAvailable;

        // Update the seat availability in the database
        seat.IsAvailable = isAvailable;
        
        // Find the corresponding ShowTime for the seat
        var showTime = db.ShowTimes.FirstOrDefault(st => st.HallId == seat.HallId);
        if (showTime != null)
        {
            // Adjust SeatsAvailable based on whether the seat is now available or unavailable
            if (previousAvailability && !isAvailable)
            {
                // Seat was available, now it's unavailable
                showTime.SeatsAvailable--;
            }
            else if (!previousAvailability && isAvailable)
            {
                // Seat was unavailable, now it's available
                showTime.SeatsAvailable++;
            }

            db.SaveChanges(); // Save the seat and ShowTime changes
        }

        return Json(new { success = true });
    }

    public IActionResult ViewReservations(int hallId, int showTimeId, string? reservedBy, string? sort, string? dir, int page = 1)
    {
        TempData["Info"] = "View reservations for your showtimes here.";

        // Fetch the ShowTime along with the related Hall using showTimeId
        var showTime = db.ShowTimes.Include(st => st.Hall)
                                   .FirstOrDefault(st => st.ShowTimeId == showTimeId);

        if (showTime == null)
        {
            TempData["Error"] = "Showtime not found.";
            return RedirectToAction("ShowTimeManagement");
        }

        ViewBag.ShowTimeId = showTimeId;

        // Searching by Reserved By
        ViewBag.ReservedBy = reservedBy;
        var reservationsQuery = db.SeatReservations
                                  .Include(r => r.Seat)
                                  .Include(r => r.Person)
                                  .Where(r => r.ShowTimeId == showTimeId);

        if (!string.IsNullOrEmpty(reservedBy))
        {
            reservationsQuery = reservationsQuery.Where(r => r.Person.Name.Contains(reservedBy));
        }

        // Set default sort and direction if not provided
        if (string.IsNullOrEmpty(sort))
        {
            sort = "SeatRow"; // Default sorting by SeatRow
        }
        if (string.IsNullOrEmpty(dir))
        {
            dir = "asc"; // Default direction
        }

        // Sorting
        Func<IQueryable<SeatReservation>, IOrderedQueryable<SeatReservation>> fn = sort switch
        {
            "SeatRow" => r => r.OrderBy(x => x.Seat.SeatRow),
            "SeatColumn" => r => r.OrderBy(x => x.Seat.SeatColumn),
            "ReservedBy" => r => r.OrderBy(x => x.Person.Name),
            "ReservationDate" => r => r.OrderBy(x => x.ReservationDate),
            _ => r => r.OrderBy(x => x.Seat.SeatRow), // Default sorting by SeatRow
        };

        // Apply sorting direction
        if (dir == "des")
        {
            reservationsQuery = fn(reservationsQuery).OrderByDescending(r => r.Seat.SeatRow);
        }
        else
        {
            reservationsQuery = fn(reservationsQuery);
        }

        // Pagination
        var reservations = reservationsQuery.ToPagedList(page, 10);

        var viewModel = new ReservationDetailsVM
        {
            ShowTime = showTime,
            Reservations = reservations
        };

        if (Request.IsAjax())
        {
            return PartialView("ShowTime/_ReservationsTablePartial", viewModel);
        }

        return View("ShowTime/ViewReservations", viewModel);
    }

    public JsonResult GetSeatsAvailable(int showTimeId)
    {
        // Get the showtime with its hall and seat reservations
        var showTime = db.ShowTimes.Include(st => st.Hall)
                                   .Include(st => st.SeatReservations)  // Include SeatReservations
                                   .FirstOrDefault(st => st.ShowTimeId == showTimeId);

        if (showTime == null)
        {
            return Json(new { success = false, message = "Showtime not found" });
        }

        // Calculate the total number of seats for the hall
        int totalSeats = db.Seats.Count(s => s.HallId == showTime.HallId);

        // Calculate the number of unavailable seats (those marked as unavailable)
        int unavailableSeats = db.Seats.Count(s => s.HallId == showTime.HallId && !s.IsAvailable);

        // Calculate the number of reserved seats
        int reservedSeats = db.SeatReservations.Count(sr => sr.ShowTimeId == showTimeId && sr.IsReservation);

        // Calculate the available seats, ensuring no double counting
        int availableSeats = totalSeats - unavailableSeats - reservedSeats;

        // Update the SeatsAvailable field in the ShowTime table
        showTime.SeatsAvailable = availableSeats;

        // Save changes to the database
        db.SaveChanges();

        // Return the updated available seats to the client
        return Json(new { success = true, availableSeats });
    }


    public async Task<IActionResult> OrderManagement(string? searchTerm, string? sort, string? dir, int page = 1)
    {
        TempData["Info"] = "Welcome to Order Management. Manage your orders here.";

        // Searching
        ViewBag.SearchTerm = searchTerm = searchTerm?.Trim() ?? "";

        // Start with the query including necessary data
        IQueryable<Ticket> ticketsQuery = db.Tickets
            .Include(t => t.Person)  // Include the person who purchased the ticket
            .Include(t => t.SeatReservations);  // Include the seat reservations for each ticket

        // If there is a search term, filter the tickets based on TicketId or PersonName
        if (!string.IsNullOrEmpty(searchTerm))
        {
            ticketsQuery = ticketsQuery.Where(t => t.TicketId.ToString().Contains(searchTerm) || t.Person.Name.Contains(searchTerm));
        }

        // Sorting
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Ticket, object> sortFunction = sort switch
        {
            "TicketId" => t => t.TicketId,
            "PersonName" => t => t.Person.Name,
            "Price" => t => t.TotalPrice,
            "Status" => t => t.IsPayment,
            _ => t => t.TicketId // Default sorting by TicketId
        };

        var sortedTickets = dir == "des"
            ? ticketsQuery.OrderByDescending(sortFunction)
            : ticketsQuery.OrderBy(sortFunction);

        // Pagination
        if (page < 1)
        {
            return RedirectToAction(nameof(OrderManagement), new { searchTerm, sort, dir, page = 1 });
        }

        var paginatedTickets = sortedTickets.ToPagedList(page, 10);

        // If the page number exceeds the page count, redirect to the last page
        if (page > paginatedTickets.PageCount && paginatedTickets.PageCount > 0)
        {
            return RedirectToAction(nameof(OrderManagement), new { searchTerm, sort, dir, page = paginatedTickets.PageCount });
        }

        // Prepare the ViewModel with paginated tickets and other parameters
        var model = new OrderManagementViewModel
        {
            Tickets = paginatedTickets,
            SearchTerm = searchTerm,
            Sort = sort,
            Dir = dir,
            CurrentPage = page
        };

        // Return the full page or partial for AJAX
        if (Request.IsAjax())
        {
            return PartialView("Order/_OrderTablePartial", model);
        }

        return View("Order/OrderManagement", model);
    }


    public async Task<IActionResult> getOrderDetails(string ticketId)
    {
        var ticket = await db.Tickets
            .Include(t => t.SeatReservations)
                .ThenInclude(sr => sr.Seat) // Ensure Seat is included
                .ThenInclude(s => s.Hall)  // Ensure Hall is included
            .Include(t => t.SeatReservations)
                .ThenInclude(sr => sr.ShowTime) // Ensure ShowTime is included
            .FirstOrDefaultAsync(t => t.TicketId == ticketId);

        if (ticket == null)
            return NotFound();  // Return a 404 if the ticket is not found

        var snackOrders = await db.SnackOrders
            .Where(so => so.TicketId == ticketId)
            .Include(so => so.SnackItems)
            .ThenInclude(si => si.Snack)
            .ToListAsync();

        var orderDetails = new OrderDetailsViewModel
        {
            Ticket = ticket,
            SnackOrders = snackOrders.Select(so => new SnackOrderViewModel
            {
                SnackOrderId = so.SnackOrderId,
                Date = so.Date,
                Paid = so.Paid,
                Status = so.Status,
                SnackItems = so.SnackItems.Select(si => new SnackItemViewModel
                {
                    SnackId = si.SnackId,
                    SnackName = si.Snack.SnackName,
                    Quantity = si.Quantity,
                    TotalPrice = si.totalprice
                }).ToList()
            }).ToList(),
            ShowDate = ticket.SeatReservations?.FirstOrDefault()?.ShowTime?.ShowDate, // Getting ShowDate from the first reservation
            ShowTimeSpan = ticket.SeatReservations?.FirstOrDefault()?.ShowTime?.ShowTimeSpan // Getting ShowTimeSpan from the first reservation
        };

        return View("Order/OrderDetails", orderDetails);
    }


}
