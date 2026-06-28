using EmployeeManagement.API.Configuration;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Repositories;
using EmployeeManagement.API.Sevices;

namespace EmployeeManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers
            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // MongoDB
            builder.Services.Configure<MongoDbSettings>(
                builder.Configuration.GetSection("MongoDB"));

            builder.Services.AddSingleton<MongoDbContext>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            // CORS (FIXED FOR YOUR CURRENT VUE PORT)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowVueApp", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5175") // 👈 IMPORTANT
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // ❌ DO NOT USE IN DEV (causes 307 issues)
            // app.UseHttpsRedirection();

            // CORS MUST BE HERE
            app.UseCors("AllowVueApp");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}