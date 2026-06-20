using Final_Laricy.Models;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat; 
using Microsoft.Extensions.Configuration;


namespace Final_Laricy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load user secrets (already wired by CreateBuilder, but this makes it explicit)
            builder.Configuration.AddUserSecrets<Program>();

            // Get API key from secrets
            var apiKey = builder.Configuration["OpenAI:ApiKey"];

            // Register ChatClient as a singleton
            builder.Services.AddSingleton(sp =>
            {
                return new ChatClient("gpt-4o-mini", apiKey);
            });

            builder.Services.AddDbContext<OrderContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            CreateDbIfNotExists(builder);


            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }

        private static void CreateDbIfNotExists(WebApplicationBuilder builder)
        {
            using (var serviceProvider = builder.Services.BuildServiceProvider())
            {
                try
                {
                    var context = serviceProvider.GetRequiredService<OrderContext>();
                    context.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred creating the DB.");
                }
            }
        }

    }
}
