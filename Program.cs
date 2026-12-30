using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScamChecker_JuliaMuscat_ADS6._3A.Data;
using ScamChecker_JuliaMuscat_ADS6._3A.Repositories;


namespace ScamChecker_JuliaMuscat_ADS6._3A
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
            // Inject IFeedbackRepository into the services of our application
            builder.Services.AddScoped<IFeedbackRepository, CodexFeedbackRepository>();

            // Add sign-in, with the users stored in our database
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<ScamCheckDbContext>();

            // Not signed in: pages go to the sign-in page, the API answers 401
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = 401;
                        return context.Response.WriteAsJsonAsync(new { error = "Please sign in to check a screenshot." });
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });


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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Create the two test accounts if they don't exist yet
            using (var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                var password = app.Configuration["TestAccounts:Password"];
                foreach (var name in new[] { "julia", "maria" })
                {
                    if (password != null && userManager.FindByNameAsync(name).Result == null)
                    {
                        var result = userManager.CreateAsync(new IdentityUser(name), password).Result;
                        Console.WriteLine($"Account {name} created: {result.Succeeded}");
                    }
                }
            }

            app.Run();
        }
    }
}
