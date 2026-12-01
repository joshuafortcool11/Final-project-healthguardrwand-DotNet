using System.Text.Json.Serialization;
using HealthGuardRwanda.Web.Core.Controllers;
using HealthGuardRwanda.Web.Core.Data;
using HealthGuardRwanda.Web.Core.Repositories;
using HealthGuardRwanda.Web.Core.Services;
using Microsoft.EntityFrameworkCore;
using CoreInsightsController = HealthGuardRwanda.Web.Core.Controllers.InsightsController;

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("HEALTHGUARD_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("HealthGuardDb");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set ConnectionStrings:HealthGuardDb or HEALTHGUARD_CONNECTION_STRING.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<HouseholdCategoryRepository>();
builder.Services.AddScoped<SectorRepository>();
builder.Services.AddScoped<EnrollmentOfficerRepository>();
builder.Services.AddScoped<CitizenRepository>();
builder.Services.AddScoped<EnrollmentRepository>();
builder.Services.AddScoped<CoverageVerificationRepository>();

builder.Services.AddScoped<HouseholdCategoryService>();
builder.Services.AddScoped<SectorService>();
builder.Services.AddScoped<EnrollmentOfficerService>();
builder.Services.AddScoped<CitizenService>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<CoverageVerificationService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<SeedService>();
builder.Services.AddScoped<InsightsService>();

builder.Services.AddScoped<HouseholdCategoryController>();
builder.Services.AddScoped<SectorController>();
builder.Services.AddScoped<EnrollmentOfficerController>();
builder.Services.AddScoped<CitizenController>();
builder.Services.AddScoped<EnrollmentController>();
builder.Services.AddScoped<CoverageVerificationController>();
builder.Services.AddScoped<DashboardController>();
builder.Services.AddScoped<SeedController>();
builder.Services.AddScoped<CoreInsightsController>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.Run();

