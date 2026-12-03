using ERS.Services;

namespace ERS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Core & Identity module: JWT authentication, users, patients, staff, departments, shifts
            builder.Services.AddCoreIdentityModule(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCoreIdentityModule();   // exception middleware + JWT authentication (before UseAuthorization)
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
