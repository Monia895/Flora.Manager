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
                    options.UseSqlServer(connectionString, sqlOptions =>
                        sqlOptions.EnableRetryOnFailure()));
                builder.Services.AddDatabaseDeveloperPageExceptionFilter();

                builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                })
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<ApplicationDbContext>();

<<<<<<< HEAD
=======
                builder.Services.Configure<EmailSettings>(
                    builder.Configuration.GetSection("EmailSettings"));
>>>>>>> d686962878970587b0bc0b4b94baa8f8449d0fa3

                builder.Services.AddControllersWithViews();

                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                QuestPDF.Settings.License = LicenseType.Community;

                builder.Services.AddScoped<IReportService, ReportService>();
                builder.Services.AddScoped<IPlantService, PlantService>();
                builder.Services.AddScoped<FloraManager.Mappers.PlantMapper>();
                builder.Services.AddScoped<FloraManager.Mappers.PlantSpeciesMapper>();
                builder.Services.AddScoped<FloraManager.Mappers.CareTaskMapper>();
                builder.Services.AddScoped<FloraManager.Mappers.CareProductMapper>();

                builder.Services.AddHostedService<UpcomingTasksReportBackgroundService>();

                var app = builder.Build();

                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                    var db = services.GetRequiredService<ApplicationDbContext>();
                    await db.Database.MigrateAsync();

                    foreach (var roleName in new[] { "Admin", "Opiekun", "Gość" })
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                            await roleManager.CreateAsync(new IdentityRole(roleName));
                    }

                    // admin
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    const string adminEmail = "admin@floramanager.pl";
                    const string adminPassword = "Admin123!";

                    var adminUser = await userManager.FindByEmailAsync(adminEmail);
                    if (adminUser == null)
                    {
                        var newAdmin = new ApplicationUser();
                        await userManager.SetUserNameAsync(newAdmin, adminEmail);
                        await userManager.SetEmailAsync(newAdmin, adminEmail);
                        newAdmin.EmailConfirmed = true;

                        var createResult = await userManager.CreateAsync(newAdmin, adminPassword);
                        if (createResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(newAdmin, "Admin");
                        }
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

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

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