global using Demo.Models;
global using Demo;
using Stripe;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;
using s = QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add database context with SQL Server connection
builder.Services.AddSqlServer<DB>($@"
    Data Source=(LocalDB)\MSSQLLocalDB;
    AttachDbFilename={builder.Environment.ContentRootPath}\DB.mdf;
");

// Add scoped services
builder.Services.AddScoped<Helper>();
builder.Services.AddScoped<IQRCodeGeneratorHelper, s.QRCodeGeneratorHelper>();

// Add authentication and cookie options
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";
}).AddCookie("Cookies", options =>
{
    options.LoginPath = "/Account/Login"; // Set the login path
    options.LogoutPath = "/Account/Logout"; // Set the logout path
    options.AccessDeniedPath = "/Account/AccessDenied"; // Set the access denied path
});

// Add HTTP Context Accessor
builder.Services.AddHttpContextAccessor();

// Configure session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Essential for session persistence
});

// Configure Stripe API key
StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();

// Configure SignalR
builder.Services.AddSignalR();


var app = builder.Build();

// Configure middleware pipeline
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization("en-MY");

// Enable session before authentication
app.UseSession();

// Add authentication and authorization middleware
app.UseAuthentication();    
app.UseAuthorization();

app.UseRouting();

// Map controller routes
app.MapDefaultControllerRoute();

app.MapHub<ChatHub>("/chatHub");    
// Run the application
app.Run();
