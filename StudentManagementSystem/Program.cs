using StudentManagementSystem.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
// Db and identity
builder.Services.AddDbContext<ApplicationDBcontext>(options =>
 options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
 options.Password.RequireDigit = true;
 options.Password.RequireLowercase = true;
 options.Password.RequireUppercase = true;
 options.Password.RequiredLength =6;
 options.Password.RequireNonAlphanumeric = false;
 options.User.RequireUniqueEmail = true;
})
 .AddEntityFrameworkStores<ApplicationDBcontext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<UserManager<ApplicationUser>>();
builder.Services.AddScoped<SignInManager<ApplicationUser>>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
 // The default HSTS value is30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
 app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Apply migrations and seed roles/admin user
using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 var logger = services.GetRequiredService<ILogger<Program>>();

 try
 {
 await DbInitializer.SeedRolesAndAdminAsync(services);
 }
 catch (Exception ex)
 {
 var Dblogger = services.GetRequiredService<ILogger<Program>>();
 logger.LogError(ex, "An error occurred while migrating or seeding the database.");
 throw;
 }
}

app.Run();