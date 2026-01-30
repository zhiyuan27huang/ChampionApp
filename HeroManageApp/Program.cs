using HeroManageApp.Components;
using Microsoft.EntityFrameworkCore;

namespace HeroManageApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Build the web application host - this creates the configuration, logging, and service container
            var builder = WebApplication.CreateBuilder(args);

            // Register Razor Pages and Server-side Blazor services in the dependency injection (DI) container
            // - AddRazorPages: enables rendering of Razor Pages (used here to provide the host page)
            // - AddServerSideBlazor: registers services needed for Blazor Server (SignalR, circuit management)
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();

            // Register the EF Core DbContext. This makes CharacterContext available to constructors via DI.
            // CharacterContext contains the database access configuration and DbSet properties.
            builder.Services.AddDbContext<CharacterContext>();

            // Register the repository implementation so components can request ICharacterRepository.
            // EFCharacterRepository will be created per scope (per connection/request) by the DI container.
            builder.Services.AddScoped<ICharacterRepository, EFCharacterRepository>();

            // Build the WebApplication from the configured builder.
            var app = builder.Build();

            // Configure middleware in the HTTP pipeline.
            // UseExceptionHandler and UseHsts are production-friendly error and security measures.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            // Redirect HTTP -> HTTPS and serve static files (wwwroot)
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Enable routing middleware which is required for endpoint mapping that follows
            app.UseRouting();

            // Map the SignalR hub used by Blazor Server for real-time UI updates
            app.MapBlazorHub();

            // For any unknown routes, return the host page which boots the Blazor app
            app.MapFallbackToPage("/_Host");

            // Start listening for incoming requests. This call is blocking until shutdown.
            app.Run();
        }
    }
}


