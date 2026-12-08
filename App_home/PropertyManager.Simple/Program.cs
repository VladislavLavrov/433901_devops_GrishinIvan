using Microsoft.EntityFrameworkCore;
using PropertyManager.Simple.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Database");

    for (var attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            await DatabaseInitializer.InitializeAsync(db);
            logger.LogInformation("База данных готова, записей: {Count}", await db.PropertyItems.CountAsync());
            break;
        }
        catch (Exception ex) when (attempt < 10)
        {
            logger.LogWarning(ex, "База ещё не готова, попытка {Attempt} из 10", attempt);
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Ошибка приложения. Проверьте, что контейнер базы данных запущен.");
        });
    });
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/health", async (AppDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    var count = canConnect ? await db.PropertyItems.CountAsync() : 0;
    return Results.Ok(new
    {
        status = canConnect ? "ok" : "db_unavailable",
        database = "propertymanager",
        table = "property_items",
        items = count
    });
});

app.MapGet("/api/items", async (AppDbContext db) =>
    await db.PropertyItems.OrderBy(item => item.Id).ToListAsync());

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Properties}/{action=Index}/{id?}");

app.Run();
