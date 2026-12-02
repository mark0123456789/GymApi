using GymApi.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace GymApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<GymdbContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!)
            );

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            app.UseHttpsRedirection();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
              
               
            }

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
