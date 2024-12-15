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

    // (2) Custom validation -> verify password
    if (u == null || !hp.VerifyPassword(u.Password, vm.Password))
    {
        ModelState.AddModelError("", "Login credentials not matched.");
    }

    if (ModelState.IsValid)
    {
        TempData["Info"] = "Login successfully.";

        // (3) Sign in
        hp.SignIn(u!.Email, u.Role, vm.RememberMe);

        // (4) Handle return URL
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
        // TODO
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

    // POST: Account/Register
    [HttpPost]
    public IActionResult sign_in(RegisterVM vm)
    {
        // Ensure layout is hidden when returning the view
        ViewBag.HideLayout = true;

        // Check if the email is already registered
        if (db.Persons.Any(u => u.Email == vm.Email))
        {
            ModelState.AddModelError("Email", "Email is already registered.");
        }

        // If model validation passes
        if (ModelState.IsValid)
        {
            // Get the last MemberId or start from 1 if no members exist
            int lastMemberId = db.Members.Any() ? db.Members.Max(m => m.MemberId) : 0;
            int newMemberId = lastMemberId + 1;

            // Hash the password
            string hashedPassword = hp.HashPassword(vm.Password);

            // Create a new Member instance
            var member = new Member
            {
                MemberId = newMemberId,                 // Incremented MemberId
                Name = vm.Name,
                Email = vm.Email,
                Password = hashedPassword,             
                MemberRegistrationDate = DateTime.Now, 
                MembershipType = "Bronze",             
                Role = "Member"
            };

            // Add the member to the database
            db.Members.Add(member);
            db.SaveChanges();

            TempData["Info"] = "Registration successful. Please login.";
            return RedirectToAction("sign_in");
        }

        // If validation fails, return the view with the validation messages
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
            // TODO
            string password = hp.RandomPassword();

            // Update user (admin or member) record
            // TODO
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
        if (user == null) return RedirectToAction("Index", "Home"); // Handle invalid user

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


}
