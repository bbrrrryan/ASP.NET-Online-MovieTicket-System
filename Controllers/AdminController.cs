using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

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
        // (1) Searching ------------------------
        ViewBag.Name = name = name?.Trim() ?? "";

        var searched = db.Halls.Where(h => h.Name.Contains(name));

        // (2) Sorting --------------------------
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

        // (3) Pagination -----------------------
        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var paginatedHalls = sortedHalls.ToPagedList(page, 10);

        if (page > paginatedHalls.PageCount && paginatedHalls.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, page = paginatedHalls.PageCount });
        }

        // (4) Preparing the ViewModel ----------
        var model = new HallInsertVM
        {
            Halls = paginatedHalls
        };

        // (5) AJAX Support ---------------------
        if (Request.IsAjax())
        {
            return PartialView("Hall/_HallsTablePartial", model); // Only return the updated partial
        }

        return View("Hall/HallManagement", model); // Full page load for non-AJAX requests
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
            // Delete all seats associated with this hall first
            var seatsToDelete = db.Seats.Where(s => s.HallId == hall.HallId).ToList();
            db.Seats.RemoveRange(seatsToDelete);

            // Then delete the hall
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
                var movieDuration = TimeSpan.Parse(st.Movie.Duration);
                var showEndTime = st.ShowTimeSpan + movieDuration;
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



    public IActionResult ShowTimeManagement(string? name, string? sort, string? dir, int page = 1)
    {
        // (1) Searching ------------------------
        ViewBag.Name = name = name?.Trim() ?? "";

        var searchedShowTimes = db.ShowTimes
                                  .Include(s => s.Movie)  // Include related entities if needed
                                  .Include(s => s.Hall)
                                  .Where(s => string.IsNullOrEmpty(name)
                                  || s.Movie.MovieName.Contains(name)
                                  || s.Hall.Name.Contains(name));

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
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var paginatedShowTimes = sortedShowTimes.ToPagedList(page, 10);

        if (page > paginatedShowTimes.PageCount && paginatedShowTimes.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, page = paginatedShowTimes.PageCount });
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
        if (ModelState.IsValid)
        {
            // Validate ShowDate
            if (vm.ShowDate < DateTime.Today || vm.ShowDate > DateTime.Today.AddDays(7))
            {
                ModelState.AddModelError("ShowDate", "Show date must be within 7 days from today.");
            }

            // Validate ShowTimeSpan (1 AM to 10 AM should not be allowed)
            if (vm.ShowTimeSpan.Hours >= 1 && vm.ShowTimeSpan.Hours < 10)
            {
                ModelState.AddModelError("ShowTimeSpan", "Showtime cannot be between 1 AM and 10 AM.");
            }

            if (ModelState.IsValid)
            {
                // Fetch the selected hall from the database to get the number of seats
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
                        var newShowTime = new ShowTime
                        {
                            MovieId = vm.MovieId,
                            HallId = vm.HallId,
                            ShowDate = vm.ShowDate,
                            ShowTimeSpan = vm.ShowTimeSpan,
                            SeatsAvailable = vm.SeatsAvailable
                        };

                        // Add the new showtime to the database
                        db.ShowTimes.Add(newShowTime);
                        db.SaveChanges();

                        // Mark the appropriate number of seats as available
                        MarkSeatsAsAvailable(selectedHall, vm.SeatsAvailable);

                        TempData["Info"] = "Showtime added successfully.";
                        return RedirectToAction("ShowTimeManagement");
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "An error occurred while adding the showtime. Please try again.";
                    }
                }
            }
        }

        // If validation fails, repopulate the SelectLists for movies and halls
        var movies = db.Movies.ToList();
        var halls = db.Halls.ToList();

        var movieSelectList = movies.Select(m => new SelectListItem
        {
            Value = m.MovieId.ToString(),
            Text = m.MovieName,
            Selected = m.MovieId == vm.MovieId
        }).ToList();

        var hallSelectList = halls.Select(h => new SelectListItem
        {
            Value = h.HallId.ToString(),
            Text = h.Name,
            Selected = h.HallId == vm.HallId
        }).ToList();

        vm.Movies = movieSelectList;
        vm.Halls = hallSelectList;

        return View("ShowTime/ShowTimeAdd", vm);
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
            var showTime = db.ShowTimes.Find(id);

            if (showTime == null)
            {
                TempData["Error"] = "Showtime not found.";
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
            TempData["Error"] = "An error occurred while deleting the showtime. Please try again.";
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
    public IActionResult SeatManagement(int hallId, int showTimeId)
    {
        // Fetch the showtime and the corresponding hall
        var showTime = db.ShowTimes.Include(s => s.Hall).FirstOrDefault(s => s.ShowTimeId == showTimeId);

        if (showTime == null)
        {
            TempData["Error"] = "Showtime not found.";
            return RedirectToAction("ShowTimeManagement");
        }

        // Check if the hall is null or if the hallId does not match the showtime hallId
        var hall = showTime.Hall;
        if (hall == null || hall.HallId != hallId)
        {
            TempData["Error"] = "Hall not found or mismatch.";
            return RedirectToAction("ShowTimeManagement");
        }

        // Fetch all seats for the given hall
        var seats = db.Seats.Where(s => s.HallId == hallId).ToList();

        // If no seats are found, display an error message
        if (seats == null || seats.Count == 0)
        {
            TempData["Error"] = "No seats found for this hall.";
            return RedirectToAction("ShowTimeManagement");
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
            ShowTime = showTime,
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

        // Update seat availability
        seat.IsAvailable = isAvailable;

        // Find the corresponding ShowTime
        var showTime = db.ShowTimes.FirstOrDefault(st => st.HallId == seat.HallId);
        if (showTime != null)
        {
            // Recalculate available seats for the showtime
            int availableSeats = db.Seats.Count(s => s.HallId == showTime.HallId && s.IsAvailable);

            // Update SeatsAvailable in ShowTime
            showTime.SeatsAvailable = availableSeats;

            db.SaveChanges();
        }

        return Json(new { success = true });
    }


    public IActionResult MovieManagement(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? ""; // Sanitize the name input

        var searched = db.Movies.Include(m => m.MovieCategory)
                                .Where(m => m.MovieName.Contains(name));

        // Sorting
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Movie, object> fn = sort switch
        {
            "Name" => m => m.MovieName,
            "Duration" => m => m.Duration,
            "Price" => m => m.Price,
            "Category" => m => m.MovieCategory.Name,
            "Description" => m => m.Description,
            "Trailer" => m => m.Trailer,
            _ => m => m.MovieName, // Default sort by MovieName
        };

        var sorted = dir == "des"
            ? searched.OrderByDescending(fn)
            : searched.OrderBy(fn);

        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var m = sorted.ToPagedList(page, 10);
        var movieCategories = db.MovieCategories.ToList();

        var viewModel = new MovieInsertVM
        {
            Movies = m,
            MovieCategories = movieCategories
        };

        if (Request.IsAjax())
        {
            // Return partial view for AJAX requests
            return PartialView("Movie/_MoviesTablePartial", viewModel);
        }

        // Return full view for normal requests
        return View("Movie/MovieManagement", viewModel);
    }

    [HttpPost]
    public IActionResult MovieManagement(MovieInsertVM vm)
    {
        if (vm.Image != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.Image);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("Image", errorMessage);
            }
        }

        if (ModelState.IsValid)
        {
            var newMovie = new Movie
            {
                MovieName = vm.MovieName,
                Duration = vm.Duration,
                Description = vm.Description,
                Price = vm.Price,
                Trailer = vm.Trailer,
                MovieCategoryId = vm.Category,
                Image = hp.SavePhoto(vm.Image, "movies")
            };

            db.Movies.Add(newMovie);
            db.SaveChanges();

            TempData["Info"] = "Movie inserted.";
            return RedirectToAction("Index");
        }

        // Instead of ToList(), use ToPagedList to get IPagedList<Movie>
        var pageNumber = vm.Page ?? 1;  // Use the current page or default to 1
        var pageSize = 10; // Define the page size

        // Get the movies as IPagedList (pagination)
        var pagedMovies = db.Movies.Include(m => m.MovieCategory)
                                   .OrderBy(m => m.MovieName) // You can apply your sorting logic here
                                   .ToPagedList(pageNumber, pageSize);

        // Set the Movies property to the paged list of movies
        vm.Movies = pagedMovies;

        return View("Movie/MovieManagement", vm);
    }


    public IActionResult MovieUpdate(int id)
    {
        var movie = db.Movies.Include(m => m.MovieCategory).FirstOrDefault(m => m.MovieId == id);
        var categories = db.MovieCategories.ToList();

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        var model = new MovieUpdateVM
        {
            MovieId = movie.MovieId,
            MovieName = movie.MovieName,
            Duration = movie.Duration,
            Description = movie.Description,
            Price = movie.Price,
            Trailer = movie.Trailer,
            Category = movie.MovieCategoryId,
            ExistingImagePath = movie.Image,
            MovieCategories = categories
        };

        return View("Movie/MovieUpdate", model);
    }


    // POST: Movie/UpdateMovie
    [HttpPost]
    public IActionResult UpdateMovie(MovieUpdateVM vm)
    {
        var movie = db.Movies.Find(vm.MovieId);

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        if (vm.ImageURL != null)
        {
            // TODO
            hp.DeletePhoto(movie.Image, "movies");
            movie.Image = hp.SavePhoto(vm.ImageURL, "movies");
        }

        if (ModelState.IsValid)
        {
            // 更新电影信息
            movie.MovieName = vm.MovieName;
            movie.Duration = vm.Duration;
            movie.Description = vm.Description;
            movie.Price = vm.Price;
            movie.Trailer = vm.Trailer;
            movie.MovieCategoryId = vm.Category;

            // 处理图片上传
            if (vm.ImageURL != null)
            {
                hp.DeletePhoto(movie.Image, "movies");
                movie.Image = hp.SavePhoto(vm.ImageURL, "movies");
            }

            // 保存到数据库
            db.SaveChanges();

            TempData["Info"] = "Movie updated successfully.";
            return RedirectToAction("Index");
        }

        // 如果有验证错误，重新返回编辑页面
        vm.Image = movie.Image;  // 保持当前图片
        return View(vm);
    }

    // POST: Product/Delete
    [HttpPost]
    public IActionResult MovieDelete(int? id)
    {
        var movie = db.Movies.Find(id);

        if (movie != null)
        {
            // TODO
            hp.DeletePhoto(movie.Image, "movies");
            db.Movies.Remove(movie);
            db.SaveChanges();

            TempData["Info"] = "Movies deleted.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult MovieCategoryInsert(string Name)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction("MovieManagement");
        }

        var category = new MovieCategory
        {
            Name = Name
        };

        db.MovieCategories.Add(category);
        db.SaveChanges();

        TempData["Info"] = "Category added successfully.";
        return RedirectToAction("MovieManagement");
    }

    public IActionResult SnackManagement()
    {
        var categories = db.SnackCategories.ToList();
        return View("Snack/SnackManagement", categories);
    }

    public IActionResult SnackCategoryInsert()
    {
        var vm = new SnackCategoryInsertVM
        {
            Name = ""
        };

        return View("Snack/SnackCategoryInsert", vm);
    }

    [HttpPost]
    public IActionResult SnackCategoryInsert(SnackCategoryInsertVM vm)
    {
        if (ModelState.IsValid)
        {
            db.SnackCategories.Add(new SnackCategory { SnackCategoryName = vm.Name });
            db.SaveChanges();

            TempData["Info"] = "Category inserted.";
            return RedirectToAction("Index");
        }

        return View("Snack/SnackCategoryInsert", vm);
    }
}
