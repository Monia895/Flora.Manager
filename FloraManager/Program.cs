using FloraManager.Data;
using FloraManager.Mappers;
using FloraManager.Models;
using FloraManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using QuestPDF.Infrastructure;


namespace FloraManager
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var logger = LogManager.Setup()
                .LoadConfigurationFromAppSettings()
                .GetCurrentClassLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                builder.Logging.ClearProviders();
                builder.Host.UseNLog();

                var connectionString = builder.Configuration
                    .GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Brak connection stringa 'DefaultConnection'.");

                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(connectionString));
                builder.Services.AddDatabaseDeveloperPageExceptionFilter();

                builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
                {
                    //zmienic na true w przyszłości
                    options.SignIn.RequireConfirmedAccount = false;
                })
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<ApplicationDbContext>();

                builder.Services.Configure<EmailSettings>(
                    builder.Configuration.GetSection("EmailSettings"));

                builder.Services.AddControllersWithViews();

                builder.Services.AddScoped<IPlantService, PlantService>();
                builder.Services.AddScoped<PlantMapper>();

                builder.Services.AddHostedService<UpcomingTasksReportBackgroundService>();

                QuestPDF.Settings.License = LicenseType.Community;

                builder.Services.AddScoped<IReportService, ReportService>();

                var app = builder.Build();

                using (var scope = app.Services.CreateScope())
                {
                    var roleManager = scope.ServiceProvider
                        .GetRequiredService<RoleManager<IdentityRole>>();

                    foreach (var roleName in new[] { "Admin", "Opiekun", "Gość" })
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                            await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }

                if (app.Environment.IsDevelopment())
                {
                    app.UseMigrationsEndPoint();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                app.UseRouting();
                app.UseAuthorization();

                app.MapStaticAssets();
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                    .WithStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Aplikacja zatrzymała się z powodu nieobsłużonego wyjątku.");
                throw;
            }
            finally
            {
                LogManager.Shutdown();
            }
        }
    }
}