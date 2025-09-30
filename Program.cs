using Microsoft.EntityFrameworkCore;
using kandalaila.Services;
using kandalaila.Models;
using kandalaila.Data; // <-- Add this line

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Bind MongoDB settings from appsettings.json
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDBSettings")
);

// Get MongoDB settings from configuration
var mongoDBSettings = builder.Configuration
    .GetSection("MongoDBSettings")
    .Get<MongoDBSettings>();

if (mongoDBSettings != null)
{
    // Use the correct connection string format for MongoDB.EntityFrameworkCore
    builder.Services.AddDbContext<RestaurantReservationDBContext>(options =>
        options.UseMongoDB(
            mongoDBSettings.AtlasURI!.Replace("<db_password>", "your_real_password"), // Replace with your actual password
            mongoDBSettings.DatabaseName!
        )
    );
}

// Register services for dependency injection
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Restaurant}/{action=Index}/{id?}"
);

app.Run();
