using BAPublications.Data;
using BAPublications.Repositories;
using BAPublications.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting BA Publications application");

    var builder = WebApplication.CreateBuilder(args);

    // Replace the default logging providers with Serilog, using the same config as above.
    builder.Host.UseSerilog();

    // Razor Pages
    builder.Services.AddRazorPages();

    // EF Core (SQLite)
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Generic repository
    builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

    // Service layer
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<IPublicationService, PublicationService>();

    // File storage  injected into PublicationService, kept separate so file I/O isn't mixed into publication business logic
     
    builder.Services.AddScoped<IFileStorageService, FileStorageService>();

    var app = builder.Build();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // Logs one line per request (method, path, status, elapsed time). If an unhandled
    // exception happens partway through a request, this middleware attaches it to the
    // log entry as an Error level event bef it continues propagating so unexpected
    // exceptions always get written to Logs/log-*.txt even outside the /Error page.
    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();
    app.UseAuthorization();

    app.MapRazorPages();

    // Create the database on startup.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();
        DbSeeder.Seed(db);
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
