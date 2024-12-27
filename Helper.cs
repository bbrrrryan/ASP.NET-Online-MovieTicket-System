using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.Http;

namespace Demo;

public class Helper
{
    private readonly IWebHostEnvironment en;
    private readonly IHttpContextAccessor ct;
    private readonly IConfiguration cf;


    public Helper(IWebHostEnvironment en, IHttpContextAccessor ct, IConfiguration cf)
    {
        this.en = en;
        this.ct = ct;
        this.cf = cf;
    }


    // ------------------------------------------------------------------------
    // Photo Upload
    // ------------------------------------------------------------------------

    public string ValidatePhoto(IFormFile f)
    {
        var reType = new Regex(@"^image\/(jpeg|png)$", RegexOptions.IgnoreCase);
        var reName = new Regex(@"^.+\.(jpeg|jpg|png)$", RegexOptions.IgnoreCase);

        if (!reType.IsMatch(f.ContentType) || !reName.IsMatch(f.FileName))
        {
            return "Only JPG and PNG photo is allowed.";
        }
        else if (f.Length > 1 * 1024 * 1024)
        {
            return "Photo size cannot more than 1MB.";
        }

        return "";
    }

    public string SavePhoto(IFormFile f, string folder)
    {
        // TODO
        var file = Guid.NewGuid().ToString("n") + ".jpg"; //Genrate unique file name
        var path = Path.Combine(en.WebRootPath, folder, file); //get the full local file path

        var options = new ResizeOptions
        {
            Size = new(200, 200),
            Mode = ResizeMode.Crop, //setting size by using crop
        };

        //Install the extension library that to crop and resize the photo
        using var stream = f.OpenReadStream(); //Load the image from  the uploaded file
        using var img = SixLabors.ImageSharp.Image.Load(stream);
        img.Mutate(x => x.Resize(options)); //Resize and save
        img.Save(path);

        return file;
    }

    public string SaveMovie(IFormFile f, string folder)
    {
        try
        {
            if (f == null)
            {
                throw new ArgumentNullException(nameof(f), "Uploaded file is null.");
            }

            // Validate file
            if (f.Length == 0)
            {
                throw new ArgumentException("Uploaded file is empty.");
            }

            var file = Guid.NewGuid().ToString("n") + ".jpg"; // Generate unique file name
            var path = Path.Combine(en.WebRootPath, folder, file); // Get the full local file path

            // Ensure the folder exists
            if (!Directory.Exists(Path.Combine(en.WebRootPath, folder)))
            {
                Directory.CreateDirectory(Path.Combine(en.WebRootPath, folder));
            }

            // Resize options
            var options = new ResizeOptions
            {
                Size = new(200, 200),
                Mode = ResizeMode.Crop, // Setting size by using crop
            };

            // Use ImageSharp to process the image
            using var stream = f.OpenReadStream(); // Load the image from the uploaded file
            using var img = SixLabors.ImageSharp.Image.Load(stream);
            img.Mutate(x => x.Resize(options)); // Resize and save
            img.Save(path);

            return file;
        }
        catch (ArgumentNullException ex)
        {
            // Log the exception and rethrow or return a meaningful error message
            Console.WriteLine($"Error: {ex.Message}");
            return "Error: File upload failed because the file is null.";
        }
        catch (ArgumentException ex)
        {
            // Log the exception and rethrow or return a meaningful error message
            Console.WriteLine($"Error: {ex.Message}");
            return "Error: File upload failed because the file is empty.";
        }
        catch (Exception ex)
        {
            // Catch other exceptions
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return "Error: An unexpected error occurred while saving the movie.";
        }
    }


    public void DeletePhoto(string file, string folder)
    {
        // TODO
        file = Path.GetFileName(file);
        var path = Path.Combine(en.WebRootPath, folder, file);
        File.Delete(path);
    }





    // ------------------------------------------------------------------------
    // Security Helper Functions
    // ------------------------------------------------------------------------

    private readonly PasswordHasher<object> ph = new();
    public string HashPassword(string password)
    {
        return ph.HashPassword(0, password);
    }

    public bool VerifyPassword(string hash, string password)
    {
        return ph.VerifyHashedPassword(0, hash, password)
            == PasswordVerificationResult.Success;
    }

    public void SignIn(string email, string role, bool rememberMe)
    {
        // (1) Claim, identity and principal
        List<Claim> claims =
            [
                new(ClaimTypes.Name, email),
                new(ClaimTypes.Role, role),
            ];


        ClaimsIdentity identity = new(claims, "Cookies");


        ClaimsPrincipal principal = new(identity);

        // (2) Remember me (authentication properties)
        AuthenticationProperties properties = new()
        {
            IsPersistent = rememberMe,
        };

        // (3) Sign in
        ct.HttpContext!.SignInAsync(principal, properties);
    }

    public void SignOut()
    {
        // Sign out
        ct.HttpContext!.SignOutAsync();
    }

    public string RandomPassword()
    {
        string s = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string password = "";

        Random r = new();

        for (int i = 1; i <= 10; i++)
        {
            password += s[r.Next(s.Length)];
        }
        return password;
    }

    public void SendEmail(string toEmail, string subject, string body)
    {
        string user = cf["Smtp:User"] ?? "";
        string pass = cf["Smtp:Pass"] ?? "";
        string name = cf["Smtp:Name"] ?? "";
        string host = cf["Smtp:Host"] ?? "";
        int port = cf.GetValue<int>("Smtp:Port");

        var mail = new MailMessage
        {
            From = new MailAddress(user, name),
            Subject = subject,
            Body = body,
            IsBodyHtml = true // Set to true if you are sending HTML content
        };

        mail.To.Add(toEmail); // Add recipient email

        using var smtp = new SmtpClient
        {
            Host = host,
            Port = port,
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass),
        };

        smtp.Send(mail);
    }


    // ------------------------------------------------------------------------
    // Shopping Cart Helper Functions
    // ------------------------------------------------------------------------

    public Dictionary<string, int> GetCart()
    {
        // TODO
        return ct.HttpContext!.Session.Get<Dictionary<string, int>>("Cart") ?? [];
    }

    public void SetCart(Dictionary<string, int>? dict = null)
    {
        if (dict == null)
        {
            // TODO
            ct.HttpContext!.Session.Remove("Cart");
        }
        else
        {
            // TODO
            ct.HttpContext!.Session.Set("Cart", dict);
        }
    }

    // ------------------------------------------------------------------------
    // Email Helper Functions
    // ------------------------------------------------------------------------

    public void SendEmail(MailMessage mail)
    {
        string user = cf["Smtp:User"] ?? "";
        string pass = cf["Smtp:Pass"] ?? "";
        string name = cf["Smtp:Name"] ?? "";
        string host = cf["Smtp:Host"] ?? "";
        int port = cf.GetValue<int>("Smtp:Port");

        mail.From = new MailAddress(user, name);

        using var smtp = new SmtpClient
        {
            Host = host,
            Port = port,
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass),
        };

        smtp.Send(mail);
    }
}