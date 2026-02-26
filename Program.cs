using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TransportManagement;
using TransportManagement.Data; // Ensure this matches your namespace

var builder = WebApplication.CreateBuilder(args);

// 1. Connection String Setup
// DefaultConnection for Identity (Login/Auth)
var identityConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 'Con' for the actual Transport Management logic [cite: 19, 20]
var transportConnectionString = builder.Configuration.GetConnectionString("Con")
    ?? throw new InvalidOperationException("Connection string 'Con' not found.");

// 2. Add DbContexts to the container
// Context for Identity/User Management
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(identityConnectionString));

// Context for Transport Management (Vehicles, Trips, Bookings) [cite: 14, 127]
builder.Services.AddDbContext<TransportDbContext>(options =>
    options.UseSqlServer(transportConnectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 3. Configure Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = false; // Easier for testing
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 4. Add MVC and Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// 5. Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseMigrationsEndPoint();
//}
if (!app.Environment.IsDevelopment())
{
app.UseExceptionHandler("/Home/Error");
}
else
{
app.UseDeveloperExceptionPage();
}
//else
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Ensure Authentication is called before Authorization
app.UseAuthorization();

// 6. Define Routes [cite: 22, 135]
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
var scope = app.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<TransportManagement.Data.TransportDbContext>();

var runner = new TransportManagementApp(context);
runner.Run();

app.Run();