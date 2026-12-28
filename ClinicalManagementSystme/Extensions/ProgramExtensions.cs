using ClinicalManagementSystme.Contexts;
using ClinicalManagementSystme.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementSystme.Extensions
{
    public static class ProgramExtensions
    {

        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var container = app.Services.CreateScope();

            var context = container.ServiceProvider.GetRequiredService<ClinicContext>();
            var logger = container.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending =await context.Database.GetPendingMigrationsAsync();
            if (pending.Count() > 0)
            {
                await context.Database.MigrateAsync();
                logger.LogInformation("Apply Pending Migrations");
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding","Files");
            await ClinicSeeding.DataSeeder(context,folderPath, logger);
        }
    }
}
