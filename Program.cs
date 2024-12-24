global using Demo.Models;
global using Demo;
using Stripe;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;
using s = QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure SQL Server
builder.Services.AddSqlServer<DB>($@"
    Data Source=(LocalDB)\MSSQLLocalDB;
    AttachDbFilename={builder.Environment.ContentRootPath}\DB.mdf;
");

// Register services
builder.Services.AddScoped<Helper>();

// Configure session
builder.Services.AddDistributedMemoryCache();  // Add memory cache for sessions
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Optional: set session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication
builder.Services.AddAuthentication().AddCookie();

// HTTP Context Accessor
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IQRCodeGeneratorHelper, s.QRCodeGeneratorHelper>();
// Add session
builder.Services.AddSession();
// TODO

var app = builder.Build();

// Enable session
app.UseSession();

// Ensure that authentication and routing are set in the correct order
app.UseHttpsRedirection();
app.UseStaticFiles();

StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization(); // Ensure authorization middleware is also used

// Default route
app.MapDefaultControllerRoute();

// Run the app
app.Run();