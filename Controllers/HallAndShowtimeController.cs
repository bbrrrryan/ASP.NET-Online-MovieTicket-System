using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

[Route("Hall")]
public class HallAndShowtimeController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;

    public HallAndShowtimeController(DB db, IWebHostEnvironment en, Helper hp)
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
            // Create a new Hall entity based on the ViewModel
            var newHall = new Hall
            {
                Name = vm.HallName,
                NumberOfSeats = vm.NumberOfSeats
            };

            // Add the new Hall to the database
            db.Halls.Add(newHall);
            db.SaveChanges();

            // Provide feedback to the user
            TempData["Info"] = "Hall added successfully.";
            return RedirectToAction("HallManagement");
        }

        // If ModelState is invalid, reload the halls for the view
        var halls = db.Halls.OrderBy(h => h.HallId).ToPagedList(1, 10); // Default to page 1
        vm.Halls = halls;
        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage); // Log errors to console
            }
            TempData["Info"] = "Hall add error. Please check input values.";
        }
        return View("Hall/HallManagement", vm);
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
            hall.Name = vm.HallName;
            hall.NumberOfSeats = vm.NumberOfSeats;

            db.SaveChanges();

            TempData["Info"] = "Hall updated successfully.";
            return RedirectToAction("HallManagement");
        }

        // If validation fails, return to the update view
        return View("Hall/HallUpdate", vm);
    }

    [HttpPost]
    public IActionResult HallDelete(int? id)
    {
        var hall = db.Halls.Find(id);

        if (hall != null)
        {
            db.Halls.Remove(hall);
            db.SaveChanges();

            TempData["Info"] = "Hall deleted successfully.";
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
            var overlappingShowtime = showtimes.FirstOrDefault(st =>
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
                IsAvailable = overlappingShowtime == null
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

                        db.ShowTimes.Add(newShowTime);
                        db.SaveChanges();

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

        // If we got here, there was a validation failure, so we need to re-populate the SelectLists
        var movies = db.Movies.ToList();
        var halls = db.Halls.ToList();

        var movieSelectList = movies.Select(m => new SelectListItem
        {
            Value = m.MovieId.ToString(),
            Text = m.MovieName,
            Selected = m.MovieId == vm.MovieId // Ensure selected movie stays selected
        }).ToList();

        var hallSelectList = halls.Select(h => new SelectListItem
        {
            Value = h.HallId.ToString(),
            Text = h.Name,
            Selected = h.HallId == vm.HallId // Ensure selected hall stays selected
        }).ToList();

        vm.Movies = movieSelectList;
        vm.Halls = hallSelectList;

        return View("ShowTime/ShowTimeAdd", vm); // Return the ViewModel with the selected values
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
}
