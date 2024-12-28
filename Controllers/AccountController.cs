using System.Numerics;
using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;

namespace Demo.Controllers;

public class AccountController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;
    private readonly IQRCodeGeneratorHelper qRCodeGeneratorHelper;

    public AccountController(DB db, IWebHostEnvironment en, Helper hp, IQRCodeGeneratorHelper qRCodeGeneratorHelper)
    {

        this.db = db;
        this.en = en;
        this.hp = hp;
        this.qRCodeGeneratorHelper = qRCodeGeneratorHelper;
    }



    // ------------------------------------------------------------------------
    // Login
    // ------------------------------------------------------------------------

    // GET: Account/Login
    public IActionResult Login()
    {
        ViewBag.HideLayout = true;
        return View();
    }

    // POST: Account/Login
    [HttpPost]
    public IActionResult Login(LoginVM vm, string? returnURL)
    {
        ViewBag.HideLayout = true;

        if (string.IsNullOrWhiteSpace(vm.Password))
        {
            TempData["Info"] = "Password cannot be empty.";
            return RedirectToAction("Login", "Account");
        }

        // (1) Get user (admin or member) record based on email
        var u = db.Persons.FirstOrDefault(p => p.Email == vm.Email);

        // (2) Check if user exists and is active
        if (u == null)
        {
            TempData["Info"] = "Login credentials not matched.";
            ModelState.AddModelError("", "Login credentials not matched.");
            return RedirectToAction("Login", "Account");
        }
        else if (!u.IsActive) // Check if the user's account is inactive
        {
            TempData["Info"] = "Your account is not activated. Please activate your email to continue.";
            ModelState.AddModelError("", "Your account is not activated. Please activate your email to continue.");
            return RedirectToAction("Login", "Account");
        }
        else if (!hp.VerifyPassword(u.Password, vm.Password)) // Verify password
        {
            TempData["Info"] = "Login credentials not matched.";
            ModelState.AddModelError("", "Login credentials not matched.");
            return RedirectToAction("Login", "Account");
        }

        // (3) If all validations pass
        if (ModelState.IsValid)
        {
            TempData["Info"] = "Login successfully.";

            // (4) Sign in
            hp.SignIn(u.Email, u.Role, vm.RememberMe);

            HttpContext.Session.SetInt32("PersonId", u.PersonId);

            // (5) Redirect based on role
            if (u.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin"); // Redirect to Admin page
            }
            else if (!string.IsNullOrEmpty(returnURL)) // Handle return URL
            {
                return Redirect(returnURL); // Redirect to the given return URL.
            }
            else
            {
                return RedirectToAction("Index", "Home"); // Default redirect for other users
            }
        }

        return View(vm);
    }



    // ------------------------------------------------------------------------
    // Logout
    // ------------------------------------------------------------------------


    // GET: Account/Logout

    public IActionResult Logout(string? returnURL)
    {
        // 清除 Session 或其他相关信息
        TempData["Info"] = "Logout successfully.";
        HttpContext.Session.Remove("PersonId");

        // 执行登出操作
        hp.SignOut();

        // 如果是通过 AJAX 请求登出，返回 JSON 响应
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { success = true, redirectURL = returnURL });
        }

        // 如果是普通的重定向请求，继续正常的重定向
        return RedirectToAction("Index", "Home");
    }


    // GET: Account/AccessDenied
    public IActionResult AccessDenied()
    {
        // 设置 TempData 信息
        TempData["Info"] = "Access Denied.";

        // 可以将用户重定向到主页，或者其他你希望展示的页面
        return RedirectToAction("Index", "Home");
    }



    // ------------------------------------------------------------------------
    // Register
    // ------------------------------------------------------------------------

    // GET: Home/SignIn
    public IActionResult sign_in()
    {
        ViewBag.HideLayout = true;
        return View();
    }

    [HttpPost]
    public IActionResult sign_in(RegisterVM vm)
    {
        ViewBag.HideLayout = true;
        // Get the reCAPTCHA response from the form
        var recaptchaResponse = Request.Form["recaptchaResponse"];

        // Debug: Check if the reCAPTCHA response is null or empty
        if (string.IsNullOrEmpty(recaptchaResponse))
        {
            ModelState.AddModelError("", "reCAPTCHA response is missing.");
        }
        // Check if the email is already registered
        if (db.Persons.Any(u => u.Email == vm.Email))
        {
            ModelState.AddModelError("Email", "Email is already registered.");
        }

        if (ModelState.IsValid)
        {
            // Get the last MemberId or start from 1 if no members exist
            int lastMemberId = db.Members.Any() ? db.Members.Max(m => m.MemberId) : 0;
            int newMemberId = lastMemberId + 1;

            // Hash the password
            string hashedPassword = hp.HashPassword(vm.Password);

            // Create a new user record
            var member = new Member
            {
                MemberId = newMemberId,
                Name = vm.Name,
                Email = vm.Email,
                Password = hashedPassword,
                Role = "Member",
                MembershipType = "Standard",
            };

            db.Members.Add(member);
            db.SaveChanges();

            // Generate OTP for email activation
            string otp = new Random().Next(100000, 999999).ToString();
            var emailActivation = new Otp
            {
                PersonId = member.PersonId,
                Email = vm.Email,
                OTP = otp,
                GeneratedTime = DateTime.Now,
                ExpiryTime = DateTime.Now.AddMinutes(5),
                Purpose = "Account Activation"
            };

            db.Otps.Add(emailActivation);
            db.SaveChanges();

            SendActivationEmail(vm.Name, vm.Email, otp);

            return RedirectToAction("ActivateEmail", "Account", new { email = vm.Email });
        }

        return RedirectToAction("ActivateEmail", "Account", new { email = vm.Email });
    }

    private void SendActivationEmail(string name, string email, string otp)
    {
        string activationLink = Url.Action("ActivateEmail", "Account", new { email = email }, Request.Scheme);

        string emailBody = $@"
     <p>Hello {name},</p>
     <p>Here is your OTP for email activation: <strong>{otp}</strong></p>
     <p>If you were redirected or navigated away, click the link below to return to the activation page:</p>
     <p><a href='{activationLink}'>{activationLink}</a></p>
     <p>This OTP will expire in 5 minutes.</p>";

        hp.SendEmail(email, "Activate Your Account", emailBody);
    }

    // ------------------------------------------------------------------------
    // Update Profile
    // ------------------------------------------------------------------------

    [Authorize]
    public IActionResult user_profile()
    {
        // Retrieve user record based on their email from the Identity
        var user = db.Persons.FirstOrDefault(p => p.Email == User.Identity!.Name);
        if (user == null) return RedirectToAction("Index", "Home");

        // Prepare the ViewModel
        var vm = new UpdateProfileVM
        {
            Email = user.Email,
            Name = user.Name,
            PhotoURL = user is Member member ? member.MemberPhotoURL : null,
        };

        // Pass the ViewModel to the view
        return View(vm);
    }


    // GET: Account/UpdateProfile
    [Authorize(Roles = "Member")]
        public IActionResult UpdateProfile()
    {
        // Get member record based on email (PK)
        var m = db.Members.FirstOrDefault(member => member.Email == User.Identity!.Name);
        if (m == null) return RedirectToAction("Index", "Home");

        var vm = new UpdateProfileVM
        {
            Email = m.Email,
            Name = m.Name,
            Phone = m.Phone,
            Gender = m.Gender,
            Race = m.Race,
            DateOfBirth = m.DateOfBirth,
            PhotoURL = m.MemberPhotoURL,
        };

        return View(vm);
    }

    // POST: Account/UpdateProfile
    [Authorize(Roles = "Member")]
    [HttpPost]
    public IActionResult UpdateProfile(UpdateProfileVM vm)
    {
        // Get member record based on email (PK)
        var m = db.Members.FirstOrDefault(member => member.Email == User.Identity!.Name);
        if (m == null) return RedirectToAction("Index", "Home");

        // Check if the phone number is already taken by another member
        if (db.Members.Any(member => member.Phone == vm.Phone && member.Email != m.Email))
        {
            ModelState.AddModelError("Phone", "The phone number is already in use.");
        }

        // Validate the uploaded photo, if present
        if (vm.Photo != null)
        {
            var err = hp.ValidatePhoto(vm.Photo);
            if (err != "") ModelState.AddModelError("Photo", err);
        }

        // Check for validation errors
        if (!ModelState.IsValid)
        {
            // If the model is not valid, pass the existing member data back to the view
            vm.Email = m.Email;
            vm.PhotoURL = m.MemberPhotoURL;
            m.Gender = vm.Gender;
            m.Race = vm.Race;
            m.DateOfBirth = vm.DateOfBirth;
            return View(vm);
        }

        // Update member details (name and phone)
        m.Name = vm.Name;
        m.Phone = vm.Phone;
        m.Gender = vm.Gender;
        m.Race = vm.Race;
        m.DateOfBirth = vm.DateOfBirth;

        // If a new photo is uploaded, delete the old one and save the new one
        if (vm.Photo != null)
        {
            // Delete the old photo if it exists
            if (!string.IsNullOrEmpty(m.MemberPhotoURL))
            {
                hp.DeletePhoto(m.MemberPhotoURL, "User_photos");
            }

            // Save the new photo and update the member record
            m.MemberPhotoURL = hp.SavePhoto(vm.Photo, "User_photos");
        }

        db.SaveChanges();
        vm.PhotoURL = m.MemberPhotoURL;
        TempData["Info"] = "Profile updated.";

        return RedirectToAction("user_profile", "Account");
    }


    // ------------------------------------------------------------------------
    // Activation
    // ------------------------------------------------------------------------

    // GET: Account/ActivateEmail
    public IActionResult ActivateEmail(string email)
    {
        // Validate the email parameter
        if (string.IsNullOrEmpty(email))
        {
            TempData["Error"] = "Invalid activation request.";
            return RedirectToAction("sign_in"); // Redirect to SignIn or another appropriate action
        }

        // Retrieve the active OTP for the email
        var oneTimePassword = db.Otps
            .FirstOrDefault(e => e.Email == email && e.ExpiryTime > DateTime.Now);


        // Prepare the view model for OTP verification
        var vm = new VerifyEmailVM { Email = email };
        return View(vm); // Render the view for OTP verification
    }

    // POST: Account/VerifyEmail
    [HttpPost]
    public IActionResult VerifyEmail(VerifyEmailVM vm)
    {
        // Retrieve the email activation record for the provided email and check if the OTP is valid
        var oneTimePasswords = db.Otps
            .FirstOrDefault(e => e.Email == vm.Email && e.OTP == vm.OTP && e.ExpiryTime > DateTime.Now && !e.IsActivated);

        if (oneTimePasswords == null)
        {
            TempData["Error"] = "Invalid or expired OTP.";
            return RedirectToAction("ActivateEmail", "Account", new { email = vm.Email });
        }

        // OTP is valid, now activate the user's account
        var person = db.Persons.FirstOrDefault(p => p.Email == vm.Email);
        if (person != null)
        {
            person.IsActive = true;
            db.SaveChanges();
        }

        oneTimePasswords.IsActivated = true;  // Mark the OTP as used
        db.SaveChanges();

        TempData["Success"] = "Your account has been activated successfully.";

        // After successful activation, redirect to the login page
        return RedirectToAction("Login", "Account");
    }


    [HttpPost]
    public IActionResult RequestNewOtp(string email)
    {
        var user = db.Persons.FirstOrDefault(p => p.Email == email);

        if (user == null)
        {
            TempData["Error"] = "Email not found. Please register first.";
            return RedirectToAction("sign_in"); // Redirect to SignIn or another appropriate action
        }

        // Mark the old OTP as used
        var oldOtp = db.Otps
            .FirstOrDefault(e => e.Email == email && !e.IsActivated && e.ExpiryTime > DateTime.Now);

        if (oldOtp != null)
        {
            oldOtp.IsActivated = true; // Mark the old OTP as used
            db.SaveChanges();
        }

        // Generate and save a new OTP
        string otp = new Random().Next(100000, 999999).ToString();
        var oneTimePasswords = new Otp
        {
            PersonId = user.PersonId,
            Email = email,
            OTP = otp,
            GeneratedTime = DateTime.Now,
            ExpiryTime = DateTime.Now.AddMinutes(5),
            IsActivated = false, // New OTP is not activated yet
            Purpose = "Account Activation"
        };

        db.Otps.Add(oneTimePasswords);
        db.SaveChanges();

        // Send the new OTP email
        SendActivationEmail(user.Name, email, otp);

        TempData["Info"] = "A new OTP has been sent to your email. Please use it to activate your account.";
    return RedirectToAction("ActivateEmail", new { email = email });
    }

    // ------------------------------------------------------------------------
    // Password
    // ------------------------------------------------------------------------

    // GET: Account/ResetPassword
    public IActionResult ResetPassword()
    {
        ViewBag.HideLayout = true;
        return View();
    }

    // POST: Account/ResetPassword
    [HttpPost]
    public IActionResult ResetPassword(ResetPasswordVM vm)
    {
        ViewBag.HideLayout = true;

        var user = db.Persons.FirstOrDefault(p => p.Email == vm.Email);

        if (user == null)
        {
            ModelState.AddModelError("Email", "Email not found.");
            return View(vm);
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Generate OTP
                string otp = new Random().Next(100000, 999999).ToString();

                // Save OTP in the database
                var oneTimePassword = new Otp
                {
                    PersonId = user.PersonId, // Correctly reference the PersonId
                    Email = vm.Email,
                    OTP = otp,
                    GeneratedTime = DateTime.Now,
                    ExpiryTime = DateTime.Now.AddMinutes(5), // 5 minutes validity
                    Purpose = "Reset Password",
                };

                db.Otps.Add(oneTimePassword);
                db.SaveChanges();

                // Send the OTP via email
                string emailBody = $@"
            <p>Hello {user.Name},</p>
            <p>We received a request to reset your password. Here is your OTP: <strong>{otp}</strong></p>
            <p>This OTP is valid for 5 minutes. Please use it to reset your password.</p>";

                hp.SendEmail(user.Email, "Password Reset OTP", emailBody);

                TempData["Info"] = "An OTP has been sent to your email. Please use it to reset your password.";
                return RedirectToAction("VerifyResetPassword", new { email = vm.Email });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while processing your request.");
            }
        }

        return View(vm);
    }

    public IActionResult VerifyResetPassword(string email)
    {
        var vm = new VerifyPasswordOTP { Email = email };
        return View(vm);
    }

    [HttpPost]
    public IActionResult VerifyResetPassword(VerifyPasswordOTP vm)
    {
        if (ModelState.IsValid)
        {
            // Fetch OTP entry based on email and OTP from the form
            var otpEntry = db.Otps
                .FirstOrDefault(otp => otp.Email == vm.Email && otp.OTP == vm.OTP && otp.Purpose == "Reset Password");

            // Check if the OTP is valid, exists, and has not expired
            if (otpEntry == null)
            {
                ModelState.AddModelError("OTP", "Invalid OTP.");
            }
            else if (otpEntry.ExpiryTime < DateTime.Now)
            {
                ModelState.AddModelError("OTP", "The OTP has expired.");
            }
            else if (otpEntry.IsActivated)
            {
                ModelState.AddModelError("OTP", "This OTP has already been used.");
            }
            else
            {
                // OTP is valid, not expired, and not activated
                TempData["Info"] = "OTP verified. Please reset your password.";
                return RedirectToAction("SetNewPassword", new { email = vm.Email });
            }
        }

        // If the OTP is invalid, expired, or already used, return to the view with the error
        return View(vm);
    }

    public IActionResult SetNewPassword(string email)
    {
        // Fetch the latest OTP entry from the database for this email
        var otpEntry = db.Otps
      .FirstOrDefault(otp => otp.Email == email && otp.Purpose == "Reset Password");

        // If OTP does not exist, is expired, or already activated, redirect to ResetPassword
        if (otpEntry == null)
        {
            TempData["Error"] = "No OTP found for this email. Please request a new one.";
            return RedirectToAction("ResetPassword", "Account");
        }
        else if (otpEntry.IsActivated)
        {
            TempData["Error"] = "This OTP has already been used. Please request a new one.";
            return RedirectToAction("ResetPassword", "Account");
        }

        // If OTP is valid, not expired, and not used
        var vm = new NewPasswordVM { Email = email };
        return View(vm);
    }

    // POST: Account/SetNewPassword
    [HttpPost]
    public IActionResult SetNewPassword(NewPasswordVM model)
    {
        // Find the user by email
        var user = db.Persons.FirstOrDefault(p => p.Email == model.Email);

        if (user == null)
        {
            // Redirect to ResetPassword page if user not found
            return RedirectToAction("ResetPassword", "Account");
        }

        if (ModelState.IsValid)
        {
            // Update the password for the user (you should hash the password here for security)
            user.Password = model.NewPassword;  // Hashing logic should be added here
            db.SaveChanges();

            // Mark the OTP as used (set IsActivated to true)
            var otpEntry = db.Otps
                .FirstOrDefault(otp => otp.Email == model.Email && otp.Purpose == "Reset Password");

            if (otpEntry != null)
            {
                otpEntry.IsActivated = true;  // Set OTP as used
                db.SaveChanges();
            }

            // Set a success flag for password reset
            TempData["PasswordResetSuccess"] = "Your password has been successfully reset.";

            // Redirect to a confirmation page
            return RedirectToAction("PasswordResetConfirmation");
        }

        // If model is invalid, return the view with the error message
        return View(model);
    }

    // GET: Account/PasswordResetConfirmation
    public IActionResult ResetPasswordConfirmation()
    {
        var message = TempData["PasswordResetSuccess"]?.ToString();
        return View("ResetPasswordConfirmation", message);
    }


    // GET: Account/UpdatePassword
    [Authorize]
    public IActionResult UpdatePassword()
    {
        return View();
    }

    // POST: Account/UpdatePassword
    [Authorize]
    [HttpPost]
    public IActionResult UpdatePassword(UpdatePasswordVM vm)
    {
        // Get user (admin or member) record based on email (PK)
        // TODO
        var u = db.Persons.Find(User.Identity!.Name);
        if (u == null) return RedirectToAction("Index", "Home");

        // If current password not matched
        // TODO
        if (!hp.VerifyPassword(u.Password, vm.Current))
        {
            ModelState.AddModelError("Current", "Current Password not matched.");
        }

        if (ModelState.IsValid)
        {
            // Update user password (hash)
            // TODO
            u.Password = hp.HashPassword(vm.New);
            db.SaveChanges();

            TempData["Info"] = "Password updated.";
            return RedirectToAction();
        }

        return View();
    }

    // ------------------------------------------------------------------------
    // Order Detail
    // ------------------------------------------------------------------------
    public IActionResult Order()
    {
        var m = db.SnackOrders.Include(o => o.SnackItems).ThenInclude(ol => ol.Snack).Where(o => o.MemberEmail == User.Identity!.Name).OrderByDescending(o => o.SnackOrderId);

        return View(m);
    }

    public IActionResult OrderDetail(int id)
    {
        // Fetch the snack order, including related data
        var snackOrder = db.SnackOrders
            .Include(o => o.SnackItems)
            .ThenInclude(ol => ol.Snack)
            .FirstOrDefault(o => o.SnackOrderId == id && o.MemberEmail == User.Identity!.Name);

        if (snackOrder == null)
            return RedirectToAction("Order");

        // Fetch tickets associated with the snack order and ensure they are linked by SnackOrderId
        var tickets = db.SnackOrders
     .Where(so => so.SnackOrderId == id && so.MemberEmail == User.Identity!.Name) // Filter by SnackOrderId
     .Join(db.Tickets, so => so.TicketId, t => t.TicketId, (so, t) => new { so, t })
     .Join(db.SeatReservations, temp => temp.t.TicketId, sr => sr.TicketId, (temp, sr) => new { temp.so, temp.t, sr })
     .Join(db.ShowTimes, temp => temp.sr.ShowTimeId, st => st.ShowTimeId, (temp, st) => new { temp.so, temp.t, temp.sr, st })
     .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.so, temp.t, temp.sr, temp.st, m })
     .Join(db.Halls, temp => temp.st.HallId, h => h.HallId, (temp, h) => new { temp.so, temp.t, temp.sr, temp.st, temp.m, h })
     .Join(db.Seats, temp => temp.sr.SeatId, s => s.SeatId, (temp, s) => new
     {
         temp.t.TicketId,
         temp.t.TicketPrice,
         temp.t.TotalPrice,
         temp.m.MovieName,
         temp.m.MoviePoster,
         temp.st.ShowDate,
         temp.st.ShowTimeId,
         HallName = temp.h.Name, // Hall Name
         s.SeatId, // Seat ID
         s.SeatRow, // Seat Row
         s.SeatColumn // Seat Column
     })
     .GroupBy(x => new
     {
         x.TicketId,
         x.MovieName,
         x.MoviePoster,
         x.ShowDate,
         x.HallName,
         x.ShowTimeId,
         x.TicketPrice,
         x.TotalPrice
     })
     .Select(g => new TicketDetailViewModel
     {
         TicketId = g.Key.TicketId,
         MovieName = g.Key.MovieName,
         MoviePhoto = g.Key.MoviePoster,
         ShowDate = g.Key.ShowDate,
         HallName = g.Key.HallName,
         ShowTimeId = g.Key.ShowTimeId,
         TicketPrice = g.Key.TicketPrice,
         TotalPrice = g.Key.TotalPrice,
         Seats = string.Join(", ", g.Select(x => $"R- {x.SeatRow}, C- {x.SeatColumn}"))
     })
     .ToList();

        // Generate QR Code only if the order is paid
        if (snackOrder.Paid)
        {
            string qrCodeText = $"Order ID: {snackOrder.SnackOrderId}";
            byte[] qrCodeBytes = qRCodeGeneratorHelper.GenerateQRCode(qrCodeText);
            string qrCodeBase64 = $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";

            // Pass the QR Code URL to the view
            ViewBag.QRCodeImageUrl = qrCodeBase64;
        }

        // Prepare the view model
        var model = new SnackOrderViewModel
        {
            SnackOrder = snackOrder, // Assign the snack order
            Tickets = tickets // Assign the tickets list
        };

        return View(model);
    }
}
