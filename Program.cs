global using Demo.Models;
global using Demo;
using Stripe;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;
using s = QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddSqlServer<DB>($@"
    Data Source=(LocalDB)\MSSQLLocalDB;
    AttachDbFilename={builder.Environment.ContentRootPath}\DB.mdf;
");
builder.Services.AddScoped<Helper>();
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IQRCodeGeneratorHelper, s.QRCodeGeneratorHelper>();
// Add session
builder.Services.AddSession();
// TODO

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization("en-MY");
// Use session
// TODO
app.UseSession();
StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();

app.MapDefaultControllerRoute();
app.Run();
