using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2
{
    using global::WebDogApp.Contracts;
    using global::WebDogApp.Infrastucture.Data.Domain.Infrastructure1;
    using global::WebDogApp.Services;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    using WebApplication2.Data;

    namespace WebDogApp
    {
        public class Program 
        {
            public static void Main(string[] args, WebApplication webApplication)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add services to the container.
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(connectionString));
                builder.Services.AddDatabaseDeveloperPageExceptionFilter();

                builder.Services.AddDefaultIdentity<IdentityUser>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredLength = 5;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>();

                builder.Services.AddControllersWithViews();
                builder.Services.AddTransient<IBreedService, BreedService>();
                var app = builder.Build();
                app.PrepareDatabase();
                
                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseMigrationsEndPoint();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                app.MapRazorPages();

                app.Run();
                builder.Services.AddControllersWithViews();

                builder.Services.AddControllersWithViews();

                builder.Services.AddTransient<IBreedService, BreedService>();
                builder.Services.AddTransient<IDogService, DogService>();

                             

               
                {
                }

                app.PrepareDatabase();

            }
        }
    }
}