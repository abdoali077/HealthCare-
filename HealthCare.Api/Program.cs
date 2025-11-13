using FluentValidation;
using HealthCare.Api.AppDbContext;
using HealthCare.Api.Extenstions;
using HealthCare.Api.Models.User;
using HealthCare.Api.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1?? Database
            builder.Services.AddDbContext<HealthCareDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 2?? Identity
            builder.Services.AddIdentity<User, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<HealthCareDbContext>()
            .AddDefaultTokenProviders();

            // 3?? Repositories + UnitOfWork + Services
            builder.Services.AddAllDataAccessServices(builder.Configuration);

            // 4?? Authorization Policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
                options.AddPolicy("RequireNurseRole", policy => policy.RequireRole("Nurse"));
                options.AddPolicy("RequireClientRole", policy => policy.RequireRole("Client"));
            });

            // 5?? Controllers + Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //// ? 5.1 ????? ??? FluentValidation
            //builder.Services.AddValidatorsFromAssembly(typeof(CreateOrUpdateAvailabilityDtoValidator).Assembly);

            // 6?? CORS (??? Frontend)
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // 7?? Seeder
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    await DatabaseSeeder.SeedAsync(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Error occurred while seeding the database.");
                }
            }

            // 8?? Middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
