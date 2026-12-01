using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);

// 1. Добавляем MVC и Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 2. Настройка мониторинга OpenTelemetry
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics =>
    {
        metrics.AddPrometheusExporter();

        // Встроенные метрики ASP.NET Core и Kestrel, как в п. 3.5.5
        metrics.AddMeter(
            "Microsoft.AspNetCore.Hosting",
            "Microsoft.AspNetCore.Server.Kestrel");
        metrics.AddMeter("Microsoft.AspNetCore.Http.Connections");

        // Счётчик расчётов из CalculatorController
        metrics.AddMeter("Calculator.Metrics");

        // Гистограмма длительности HTTP-запросов с границами из методички
        metrics.AddView(
            "http.server.request.duration",
            new ExplicitBucketHistogramConfiguration
            {
                Boundaries =
                [
                    0, 0.005, 0.01, 0.025, 0.05, 0.075, 0.1, 0.25,
                    0.5, 0.75, 1, 2.5, 5, 7.5, 10
                ]
            });
    });

var app = builder.Build();

// 3. Конфигурация пайплайна запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// 4. Открываем эндпоинт /metrics для Prometheus
app.MapPrometheusScrapingEndpoint();

// 5. Маршрут по умолчанию на калькулятор
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}");

app.Run();