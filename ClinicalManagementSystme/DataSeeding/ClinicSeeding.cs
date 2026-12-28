using ClinicalManagementSystme.Contexts;
using ClinicalManagementSystme.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicalManagementSystme.DataSeeding
{
    public static class ClinicSeeding
    {

        public static async Task DataSeeder(ClinicContext context,string folderPath,ILogger<Program> logger,CancellationToken ct=default)
        {
            try
            {
                if(!await context.Clinics.AnyAsync())
                {
                    var clinics = LoadDataFromJSON<Clinic>("clinics.json", folderPath);
                    if (clinics.Count > 0)
                    {
                        context.Clinics.AddRange(clinics);
                    }
                }

                if (context.ChangeTracker.HasChanges())
                {
                    await context.SaveChangesAsync();
                    logger.LogInformation("Seeding data successfully");
                }
            }catch(Exception ex)
            {
                logger.LogError("Seeding Faild");
                throw ex;
            }
        }


        private static List<T> LoadDataFromJSON<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed File not found in Path {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data,options) ?? [];
        }
    }
}
