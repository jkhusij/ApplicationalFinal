using JournalApp.Data;
using JournalApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using System.Diagnostics;

namespace JournalApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Add Blazor WebView (allows web-like pages in desktop app)
        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Configure Database (SQLite)
        builder.Services.AddDbContext<JournalDbContext>(options =>
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "JournalApp",
                "journal.db"
            );

            options.UseSqlite($"Data Source={dbPath}");
        });

        // Register Services (this makes them available everywhere in the app)
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<JournalService>();
        builder.Services.AddScoped<AnalyticsService>();

        // Add MudBlazor for beautiful UI components
        builder.Services.AddMudServices();

        var app = builder.Build();

        // Initialize database on startup (create tables if they don't exist)
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            context.Database.EnsureCreated();
        }

        return app;
    }
}