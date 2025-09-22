
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using RDP_NTier_Task.BL.ServicesRepostry.CategoryServices.Classes;
using RDP_NTier_Task.BL.ServicesRepostry.CategoryServices.Interfaces;
using RDP_NTier_Task.DAL.DATA;
using RDP_NTier_Task.DAL.Repostry.CategoryRepostry;
using RDP_NTier_Task.DAL.Repostry.GenericReporstry;

namespace RDP_NTier_Task.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // project services : 

            // Get connection string from appsettings.json
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // Register DbContext with DI
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // for Repostiry : 
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


            // end project services 

            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
