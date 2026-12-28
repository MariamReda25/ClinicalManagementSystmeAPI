
using ClinicalManagementSystme.Contexts;
using ClinicalManagementSystme.Extensions;
using ClinicalManagementSystme.Profiles;
using ClinicalManagementSystme.Repository;
using ClinicalManagementSystme.Repository.Contract;
using ClinicalManagementSystme.Services;
using ClinicalManagementSystme.Services.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementSystme
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Register Services
            // Register Creating Controller object by CLR
            // + Model Binding based on Parameter type
            // + Automatic Modle state validation + Response Formatting
            builder.Services.AddControllers();

            // Register make End points documentation by OpenAPI[Json Document]
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Swager Service
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Repository Service
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            // Register Context
            builder.Services.AddDbContext<ClinicContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Register Mapper
            builder.Services.AddAutoMapper(options => options.AddProfile(new MappingProfile()));

            #endregion

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            #region Middleware pipeline

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // Any Coming Request -> Direct it to correct [Controller/End point]
            app.MapControllers();
            #endregion

            app.Run();
        }
    }
}
