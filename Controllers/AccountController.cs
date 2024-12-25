using System.Numerics;
using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers;

public class AccountController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;

    public AccountController(DB db, IWebHostEnvironment en, Helper hp)
    {

        this.db = db;
        this.en = en;
        this.hp = hp;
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

        // (1) Get user (admin or member) record based on email
        var u = db.Persons.FirstOrDefault(p => p.Email == vm.Email);

        // (2) Check if user exists and is active
        if (u == null)
        {
            TempData["Info"] = "Login credentials not matched.";
            ModelState.AddModelError("", "Login credentials not matched.");
        }
        else if (!u.IsActive) // Check if the user's account is inactive
        {
            TempData["Info"] = "Your account is not activated. Please activate your email to continue.";
            ModelState.AddModelError("", "Your account is not activated. Please activate your email to continue.");
        }
        else if (!hp.VerifyPassword(u.Password, vm.Password)) // Verify password
        {
            TempData["Info"] = "Login credentials not matched.";
            ModelState.AddModelError("", "Login credentials not matched.");
        }

        // (3) If all validations pass
        if (ModelState.IsValid)
        {
            TempData["Info"] = "Login successfully.";

            // (4) Sign in
            hp.SignIn(u.Email, u.Role, vm.RememberMe);
            HttpContext.Session.SetInt32("PersonId", u.PersonId);
            // (5) Handle return URL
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
        TempData["Info"] = "Logout successfully.";
        HttpContext.Session.Remove("PersonId");

        // Sign out
        hp.SignOut();
        HttpContext.Session.Remove("PersonId");
        return RedirectToAction("Index", "Home");
    }

    // GET: Account/AccessDenied
    public IActionResult AccessDenied(string? returnURL)
    {
        return View();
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
        var Email = Request.Form["Email"];
        var Password = Request.Form["Password"];
        var Name = Request.Form["Name"];

        // Debug: Check if the reCAPTCHA response is null or empty
        if (string.IsNullOrEmpty(recaptchaResponse))
        {
            TempData["Info"] = "reCAPTCHA response is missing.";
            ModelState.AddModelError("", "reCAPTCHA response is missing.");
        }
        if (string.IsNullOrEmpty(Email))
        {
            TempData["Info"] = "Email is missing.";
            ModelState.AddModelError("", "reCAPTCHA response is missing.");
        }
        if (string.IsNullOrEmpty(Password))
        {
            TempData["Info"] = "Password is missing.";
            ModelState.AddModelError("", "reCAPTCHA response is missing.");
        }
        if (string.IsNullOrEmpty(Name))
        {
            TempData["Info"] = "Name is missing.";
            ModelState.AddModelError("", "reCAPTCHA response is missing.");
        }
        // Check if the email is already registered
        if (db.Persons.Any(u => u.Email == vm.Email))
        {
            TempData["Info"] = "Email is already registered.";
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

        return RedirectToAction("sign_in", "Account", new { email = vm.Email });
    }

    private void SendActivationEmail(string name, string email, string otp)
    {
        string activationLink = Url.Action("ActivateEmail", "Account", new { email = email }, Request.Scheme);

        string emailBody = $@"
        <p>Hello {name},</p>
<p>We received a request for email activation. Use the OTP below to reset your password:</p>
<h3>{otp}</h3>

<p>Alternatively, you can verify your OTP by clicking the link below:</p>
<p><a href='{activationLink}'>{activationLink}</a></p>
<p>Please note: This OTP will expire in 5 minutes.</p>
<p>Thank you,<br>From GSB Team</p>";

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
            TempData["Info"] = "The phone number is already in use.";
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
            TempData["Info"] = "Invalid activation request.";
            return RedirectToAction("sign_in"); // Redirect to SignIn or another appropriate action
        }

        // Check if the email exists in the database
        var person = db.Persons.FirstOrDefault(p => p.Email == email);
        if (person == null)
        {
            TempData["Info"] = "Email not found. Please register first.";
            return RedirectToAction("sign_in"); // Redirect to sign-in or registration
        }

        // Retrieve the active OTP for the email (not expired)
        var oneTimePassword = db.Otps
            .FirstOrDefault(e => e.Email == email && e.ExpiryTime > DateTime.Now && !e.IsActivated);

        if (oneTimePassword == null)
        {
            TempData["Info"] = "No valid OTP found for this email. Please request a new OTP.";
            return RedirectToAction("RequestNewOtp", "Account", new { email = email });
        }

        // Prepare the view model for OTP verification
        var vm = new VerifyEmailVM { Email = email };
        return View(vm);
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
            TempData["Info"] = "Invalid or expired OTP.";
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

        TempData["Info"] = "Your account has been activated successfully.";

        // After successful activation, redirect to the login page
        return RedirectToAction("Login", "Account");
    }


    [HttpPost]
    public IActionResult RequestNewOtp(string email)
    {
        var user = db.Persons.FirstOrDefault(p => p.Email == email);

        if (user == null)
        {
            TempData["Info"] = "Email not found. Please register first.";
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
        var newOtp = new Otp
        {
            PersonId = user.PersonId,
            Email = email,
            OTP = otp,
            GeneratedTime = DateTime.Now,
            ExpiryTime = DateTime.Now.AddMinutes(5),
            IsActivated = false, // New OTP is not activated yet
            Purpose = "Account Activation"
        };

        db.Otps.Add(newOtp);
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

    [HttpPost]
    public IActionResult ResetPassword(ResetPasswordVM vm)
    {
        ViewBag.HideLayout = true;

        var user = db.Persons.FirstOrDefault(p => p.Email == vm.Email);

        if (user == null)
        {
            TempData["Info"] = "Email not found.";
            ModelState.AddModelError("Email", "Email not found.");
            return View(vm);
        }

        if (ModelState.IsValid)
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

            // Send the new OTP email
            SendResetEmail(user.Name, vm.Email, otp);
            return RedirectToAction("VerifyResetPassword", new { email = vm.Email });
        }

        ModelState.AddModelError("", "An error occurred while processing your request.");

        return View(vm);
    }
    // GET: Account/VerifyResetPassword
    public IActionResult VerifyResetPassword(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            TempData["Info"] = "Invalid or missing email. Please try again.";
            return RedirectToAction("ResetPassword");
        }


        var vm = new VerifyPasswordOTP { Email = email };
        return View(vm);
    }

    // POST: Account/VerifyResetPassword
    [HttpPost]
    public IActionResult VerifyResetPassword(VerifyPasswordOTP vm)
    {
        if (ModelState.IsValid)
        {
            var oneTimePasswords = db.Otps
                .FirstOrDefault(otp => otp.Email == vm.Email && otp.OTP == vm.OTP && otp.Purpose == "Reset Password" && !otp.IsActivated);

            if (oneTimePasswords == null)
            {
                TempData["Info"] = "OTP not matched.";
                return RedirectToAction("VerifyResetPassword", "Account", new { email = vm.Email });
            }

            if (DateTime.Now > oneTimePasswords.ExpiryTime)
            {
                TempData["Info"] = "Expired OTP. Request a new OTP.";
                return RedirectToAction("VerifyResetPassword", "Account", new { email = vm.Email });
            }

            // OTP is valid and not expired
            TempData["Info"] = "OTP verified. Please reset your password.";
            return RedirectToAction("SetNewPassword", new { email = vm.Email });
        }

        TempData["Info"] = "Invalid OTP format.";
        return RedirectToAction("VerifyResetPassword", "Account", new { email = vm.Email });
    }


    // GET: Account/SetNewPassword
    public IActionResult SetNewPassword(string email)
    {
        // Fetch the latest OTP entry that is valid and unactivated
        var otpEntry = db.Otps
            .Where(otp => otp.Email == email && otp.Purpose == "Reset Password" && !otp.IsActivated && DateTime.Now <= otp.ExpiryTime)
            .OrderByDescending(otp => otp.GeneratedTime)
            .FirstOrDefault();

        // If OTP does not exist, is expired, or already activated, redirect to ResetPassword
        if (otpEntry == null)
        {
            TempData["Info"] = "Invalid or expired OTP. Please request a new one.";
            return RedirectToAction("ResetPassword", "Account");
        }

        // If OTP is valid, pass email to the view for setting a new password
        var vm = new NewPasswordVM { Email = email };
        return View(vm);
    }


    [HttpPost]
    public IActionResult SetNewPassword(NewPasswordVM vm)
    {
        if (ModelState.IsValid)
        {
            // Fetch the latest unactivated and valid OTP entry for the given email
            var otpEntry = db.Otps
                .Where(otp => otp.Email == vm.Email && otp.Purpose == "Reset Password" && !otp.IsActivated && DateTime.Now <= otp.ExpiryTime)
                .OrderByDescending(otp => otp.GeneratedTime) // Ensure we're getting the latest one
                .FirstOrDefault();

            if (otpEntry == null)
            {
                TempData["Info"] = "Invalid or expired OTP. Please request a new one.";
                return RedirectToAction("VerifyResetPassword", "Account", new { email = vm.Email });
            }

            // Update the password 
            string hashedPassword = hp.HashPassword(vm.NewPassword);
            var user = db.Persons.FirstOrDefault(p => p.Email == vm.Email);
            if (user != null)
            {
                user.Password = hashedPassword;
                db.SaveChanges();
            }

            // Mark the OTP as used
            otpEntry.IsActivated = true;
            db.SaveChanges();

            TempData["Info"] = "Password reset successfully.";
            return RedirectToAction("sign_in", "Account");
        }

        TempData["Info"] = "Invalid input. Please try again.";
        return View(vm);
    }

    [HttpPost]
    public IActionResult RequestNewOtpPW(string email)
    {
        // Check if the user exists
        var user = db.Persons.FirstOrDefault(p => p.Email == email);
        if (user == null)
        {
            TempData["Info"] = "Email not found. Please register first.";
            return RedirectToAction("sign_in");
        }

        // Check if there is an unactivated OTP for the user
        var lastOtp = db.Otps
            .Where(e => e.Email == email && e.Purpose == "Reset Password" && !e.IsActivated && e.ExpiryTime > DateTime.Now)
            .OrderByDescending(e => e.GeneratedTime)
            .FirstOrDefault();

        if (lastOtp != null)
        {
            // Mark the old OTP as used if it's valid and not expired
            lastOtp.IsActivated = true; // Mark the old OTP as used
            db.SaveChanges();
        }

        // Generate a new OTP
        string otp = new Random().Next(100000, 999999).ToString();
        var newOtp = new Otp
        {
            PersonId = user.PersonId,
            Email = email,
            OTP = otp,
            GeneratedTime = DateTime.Now,
            ExpiryTime = DateTime.Now.AddMinutes(5), // New OTP valid for 5 minutes
            IsActivated = false,
            Purpose = "Reset Password"
        };

        // Save the new OTP
        db.Otps.Add(newOtp);
        db.SaveChanges();

        // Send the new OTP via email
        SendResetEmail(user.Name, email, otp);


        TempData["Info"] = "A new OTP has been sent to your email. Please use it to activate your account.";
        return RedirectToAction("VerifyResetPassword", new { email });
    }

    private void SendResetEmail(string name, string email, string otp)
    {
        string resetLink = Url.Action("VerifyResetPassword", "Account", new { email = email }, Request.Scheme);

        string emailBody = $@"
<p>Hello {name},</p>
<p>We received a request to reset your password. Use the OTP below to reset your password:</p>
<h3>{otp}</h3>
<p>If you did not request this, you can safely ignore this email.</p>
<p>Alternatively, you can verify your OTP by clicking the link below:</p>
<p><a href='{resetLink}'>{resetLink}</a></p>
<p>Please note: This OTP will expire in 5 minutes.</p>
<p>Thank you,<br>From GSB Team</p>";

        hp.SendEmail(email, "Reset Your Password", emailBody);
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
}
