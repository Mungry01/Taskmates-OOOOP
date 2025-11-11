using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskMates.Data;
using TaskMates.Services;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add MySQL/MariaDB context for TaskMates data
var taskMatesConnectionString = builder.Configuration.GetConnectionString("TaskMatesConnection") ?? throw new InvalidOperationException("Connection string 'TaskMatesConnection' not found.");
builder.Services.AddDbContext<TaskMatesDbContext>(options =>
{
    options.UseMySql(taskMatesConnectionString, new MySqlServerVersion(new Version(10, 4, 32)));
    options.EnableSensitiveDataLogging(false);
    options.EnableServiceProviderCaching(true);
});

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Register FileStorageService and FileBasedDataService (for fallback)
builder.Services.AddSingleton<FileStorageService>();
// Register DatabaseDataService as the primary data service
builder.Services.AddScoped<IDataService, DatabaseDataService>();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Initialize sample data
var fileStorage = app.Services.GetRequiredService<FileStorageService>();
await fileStorage.InitializeSampleDataAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=RoleSelection}/{id?}");
app.MapRazorPages();

app.Run();
