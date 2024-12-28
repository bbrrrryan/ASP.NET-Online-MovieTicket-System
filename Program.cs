global using Demo.Models;
global using Demo;
using Stripe;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;
using s = QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<ReservationNotifier>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddSingleton<EmailService>();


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
    options.LoginPath = "/Account/Login"; // 登录路径
    options.LogoutPath = "/Account/Logout"; // 登出路径
    options.AccessDeniedPath = "/Account/AccessDenied"; // 权限被拒绝时跳转的路径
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

app.UseRouting();  // Ensure routing happens before authentication/authorization

// Add authentication and authorization middleware
app.UseAuthentication();    
app.UseAuthorization();  // This should be after UseRouting() and before the next mapping

// Map controller routes
app.MapDefaultControllerRoute();

app.MapHub<ChatHub>("/chatHub");
app.MapHub<NotificationHub>("/notificationHub");


// Run the application
app.Run();
