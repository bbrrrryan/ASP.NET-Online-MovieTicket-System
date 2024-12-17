using System.Numerics;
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
            ModelState.AddModelError("", "Login credentials not matched.");
        }
        else if (!u.IsActive) // Check if the user's account is inactive
        {
            ModelState.AddModelError("", "Your account is not activated. Please activate your email to continue.");
        }
        else if (!hp.VerifyPassword(u.Password, vm.Password)) // Verify password
        {
            ModelState.AddModelError("", "Login credentials not matched.");
        }

        // (3) If all validations pass
        if (ModelState.IsValid)
        {
            TempData["Info"] = "Login successfully.";

            // (4) Sign in
            hp.SignIn(u.Email, u.Role, vm.RememberMe);

            // (5) Handle return URL
            if (String.IsNullOrEmpty(returnURL))
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return Redirect(returnURL); // Redirect to the given return URL.
            }
        }

        return View(vm);
    }



    // GET: Account/Logout
    public IActionResult Logout(string? returnURL)
    {
        TempData["Info"] = "Logout successfully.";

        // Sign out
        hp.SignOut();

        return RedirectToAction("Index", "Home");
    }

    // GET: Account/AccessDenied
    public IActionResult AccessDenied(string? returnURL)
    {
        return View();
    }



    // ------------------------------------------------------------------------
    // Others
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
            var emailActivation = new EmailActivation
            {
                PersonId = member.PersonId,
                Email = vm.Email,
                OTP = otp,
                GeneratedTime = DateTime.Now,
                ExpiryTime = DateTime.Now.AddMinutes(10),
                Purpose = "Account Activation"
            };

            db.EmailActivation.Add(emailActivation);
            db.SaveChanges();

            // Generate the activation link for the ActivateEmail action
            string activationLink = Url.Action("ActivateEmail", "Account", new { email = vm.Email }, Request.Scheme);

            // Send the email with OTP and activation link
            string emailBody = $@"
        <p>Hello {vm.Name},</p>
        <p>Here is your OTP for email activation: <strong>{otp}</strong></p>
        <p>If you were redirected or navigated away, click the link below to return to the activation page:</p>
        <p><a href='{activationLink}'>{activationLink}</a></p>
        <p>This OTP will expire in 10 minutes.</p>";

            hp.SendEmail(vm.Email, "Activate Your Account", emailBody);

            TempData["Info"] = "Registration successful. Please check your email to activate your account.";
            return RedirectToAction("ActivateEmail", "Account", new { email = vm.Email });
        }

        return View(vm);
    }

    // GET: Account/UpdatePassword
    [Authorize]
    public IActionResult UpdatePassword()
    {
        return View();
    }

    // POST: Account/UpdatePassword
    // TODO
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



    // GET: Account/ResetPassword
    public IActionResult ResetPassword()
    {
        return View();
    }

    // POST: Account/ResetPassword
    [HttpPost]
    public IActionResult ResetPassword(ResetPasswordVM vm)
    {
        var u = db.Persons.Find(vm.Email);

        if (u == null)
        {
            ModelState.AddModelError("Email", "Email not found.");
        }

        if (ModelState.IsValid)
        {
            // Generate random password
            string password = hp.RandomPassword();

            // Update user (admin or member) record
            u!.Password = hp.HashPassword(password);
            db.SaveChanges();
            // TODO: Send reset password email

            TempData["Info"] = $"Password reset to <b>{password}</b>.";
            return RedirectToAction();
        }

        return View();
    }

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

        // Debug view resolution (optional, can remove in production)
        if (!System.IO.File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Views", "Account", "user_profile.cshtml")))
        {
            throw new InvalidOperationException("View file 'user_profile.cshtml' is missing in /Views/Account.");
        }

        // Pass the ViewModel to the view
        return View(vm);
    }

    // GET: Account/ActivateEmail
    public IActionResult ActivateEmail(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            TempData["Error"] = "Invalid activation request.";
            return RedirectToAction("Index", "Home");
        }

        // Retrieve the email activation record for the provided email
        var emailActivation = db.EmailActivation
            .FirstOrDefault(e => e.Email == email && e.ExpiryTime > DateTime.Now);

        if (emailActivation == null)
        {
            TempData["Error"] = "Activation link expired or invalid.";
            return RedirectToAction("Index", "Home");
        }

        // Render a view that allows the user to input the OTP for verification
        var vm = new VerifyEmailVM { Email = email };
        return View(vm);
    }

    // POST: Account/VerifyEmail
    [HttpPost]
    public IActionResult VerifyEmail(VerifyEmailVM vm)
    {
        // Retrieve the email activation record for the provided email
        var emailActivation = db.EmailActivation
            .FirstOrDefault(e => e.Email == vm.Email && e.OTP == vm.OTP && e.ExpiryTime > DateTime.Now);

        if (emailActivation == null)
        {
            ModelState.AddModelError("OTP", "Invalid or expired OTP.");
            return View(vm);  
        }

        // OTP is valid, now activate the user's account
        var person = db.Persons.FirstOrDefault(p => p.Email == vm.Email);
        if (person != null)
        {
            person.IsActive = true;
            db.SaveChanges();
        }

        emailActivation.IsActivated = true;  // Mark the OTP as used
        db.SaveChanges();

        TempData["Success"] = "Your account has been activated successfully.";
        return RedirectToAction("Login", "Account"); // Redirect to login page
    }


}
