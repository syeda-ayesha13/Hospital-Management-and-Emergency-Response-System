using ERS.Core.DataStructures;
using ERS.Core.Models;
using ERS.Core.Services;
using ERS.Data;
using ERS.Services;
using Microsoft.EntityFrameworkCore;

namespace ERS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Emergency route services
            builder.Services.AddSingleton<Graph>();
            builder.Services.AddSingleton<RouteService>();
            builder.Services.AddSingleton<AmbulanceAssignmentService>();
            builder.Services.AddSingleton<EmergencyQueue>();
            builder.Services.AddSingleton<EmergencyTriageService>();

            // Database connection
            builder.Services.AddDbContext<HMERSDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // CORS configuration
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactFrontend", policy =>
                {
                    policy.WithOrigins("http://localhost:5173")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Patient integration
            builder.Services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<IStaffRepository, StaffRepository>();
            builder.Services.AddScoped<EmergencyPatientService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();

            // Controllers and Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Member 1: Core Identity and JWT
            builder.Services.AddCoreIdentityModule(builder.Configuration);

            var app = builder.Build();

            // Temporary sample road network
            var graph = app.Services.GetRequiredService<Graph>();

            graph.AddUndirectedRoad(1, 2, 4);
            graph.AddUndirectedRoad(1, 3, 2);
            graph.AddUndirectedRoad(3, 2, 1);
            graph.AddUndirectedRoad(2, 4, 5);
            graph.AddUndirectedRoad(3, 4, 8);
            graph.AddUndirectedRoad(4, 5, 2);

            // Load pending emergencies into priority queue
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider
                    .GetRequiredService<HMERSDbContext>();

                var emergencyQueue = scope.ServiceProvider
                    .GetRequiredService<EmergencyQueue>();

                var pendingEmergencies = dbContext.Emergencies
                    .AsNoTracking()
                    .Where(e => e.Status == "Pending")
                    .ToList();

                foreach (var emergency in pendingEmergencies)
                {
                    var entry = new ErEntry(
                        emergency.EmergencyId,
                        emergency.PatientId,
                        emergency.PriorityScore,
                        emergency.SeverityLevel,
                        emergency.ReportedAt
                    );

                    emergencyQueue.Enqueue(entry);
                }
            }

            // HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowReactFrontend");

            // Exception handling and JWT authentication
            app.UseCoreIdentityModule();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
