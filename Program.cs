using Microsoft.EntityFrameworkCore;
using ScamDetector_JuliaMuscat_ADS6._3A.Data;
using ScamDetector_JuliaMuscat_ADS6._3A.Repositories;


namespace ScamDetector_JuliaMuscat_ADS6._3A
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ScamCheckDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("ScamCheckerDbConnectionString")));


            // Inject IScreenshotCheckRepository into the services of our application
            builder.Services.AddScoped<IScreenshotCheckRepository, ScreenshotCheckRepository>();
            // Inject IImageRepository into the services of our application
            builder.Services.AddScoped<IImageRepository, CloudinaryImageRepository>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
