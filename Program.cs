using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Using_asp.net.Repositories;
using Mini_Erp_Using_asp.net.Services;
using Mini_Erp_Usnig_asp.net.Data;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Repositories;
using Mini_Erp_Usnig_asp.net.Services;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;

namespace Mini_Erp_Usnig_asp.net
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =========================================================
            // Database Configuration
            // =========================================================

            var connectionString =
                builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));


            // =========================================================
            // ASP.NET Core Identity
            // =========================================================

            builder.Services
            .AddIdentity<IdentityUser, IdentityRole>(options =>
             {
             options.Password.RequireDigit = false;
             options.Password.RequiredLength = 6;
             options.Password.RequireNonAlphanumeric = false;
             options.Password.RequireUppercase = false;
             options.Password.RequireLowercase = false;
             })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultUI() 
            .AddDefaultTokenProviders();


            // =========================================================
            // Identity Cookie Configuration
            // =========================================================

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });


            // =========================================================
            // MVC and Razor Pages
            // =========================================================
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();


            // =========================================================
            // Generic Repository
            // =========================================================

            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));


            // =========================================================
            // Unit of Work
            // =========================================================

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


            // =========================================================
            // Business Services
            // =========================================================

            builder.Services.AddScoped<ISalesService, SalesService >();

            builder.Services.AddScoped<IPurchaseService, PurchaseService>();

            builder.Services.AddScoped<ISalesReturnService, SalesReturnService>();

            builder.Services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();


            // =========================================================
            // Build Application
            // =========================================================

            var app = builder.Build();


            // =========================================================
            // HTTP Request Pipeline
            // =========================================================

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();


            // =========================================================
            // Razor Pages
            // =========================================================

            app.MapRazorPages();


            // =========================================================
            // MVC Routing
            // =========================================================

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            // =========================================================
            // Database Migration & Application Seed
            // =========================================================

            using (var scope = app.Services.CreateScope())
            {
                var context =
                    scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();


                // -----------------------------------------------------
                // Apply Pending Migrations
                // -----------------------------------------------------

                context.Database.Migrate();


                // -----------------------------------------------------
                // Customer Seed
                // -----------------------------------------------------

                if (!context.Customers.Any())
                {
                    context.Customers.Add(new Customer
                    {
                        Name = "العميل الافتراضي",
                        PhoneNumber = "01012345678",
                        Address = "القاهرة",
                        Balance = 0
                    });

                    context.SaveChanges();
                }


                // -----------------------------------------------------
                // Category Seed
                // -----------------------------------------------------

                Category? category =
                    context.Categories.FirstOrDefault();

                if (category == null)
                {
                    category = new Category
                    {
                        Name = "الأجهزة المنزلية",
                        Description = "الأجهزة المنزلية والكهربائية"
                    };

                    context.Categories.Add(category);

                    context.SaveChanges();
                }


                // -----------------------------------------------------
                // Products Seed
                // -----------------------------------------------------

                if (!context.Products.Any())
                {
                    context.Products.AddRange(
                        new Product
                        {
                            SKU = "AMC-001",
                            Name = "بوتاجاز AMC إيطالي - 4 شعلة",
                            Description = "بوتاجاز إيطالي عالي الجودة - 4 شعلة",
                            CostPrice = 3000,
                            SellingPrice = 4500,
                            StockQuantity = 50,
                            CategoryId = category.Id
                        },

                        new Product
                        {
                            SKU = "AMC-002",
                            Name = "بوتاجاز AMC إيطالي - 5 شعلة",
                            Description = "بوتاجاز إيطالي عالي الجودة - 5 شعلة",
                            CostPrice = 4200,
                            SellingPrice = 6000,
                            StockQuantity = 20,
                            CategoryId = category.Id
                        }
                    );

                    context.SaveChanges();
                }


                // -----------------------------------------------------
                // Supplier Seed
                // -----------------------------------------------------

                if (!context.Suppliers.Any())
                {
                    context.Suppliers.Add(new Supplier
                    {
                        Name = "ABB ARAB FOR ELECTRIC",
                        PhoneNumber = "01112223334",
                        Address = "Cairo",
                        Balance = 0
                    });

                    context.SaveChanges();
                }
            }


            // =========================================================
            // Identity Seed
            // =========================================================

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                try
                {
                    var userManager =
                        services.GetRequiredService<UserManager<IdentityUser>>();

                    var roleManager =
                        services.GetRequiredService<RoleManager<IdentityRole>>();


                    // -------------------------------------------------
                    // Create Admin Role
                    // -------------------------------------------------

                    string[] roleNames = { "Admin", "Sales", "Purchases", "Storekeeper" };

                    foreach (var roleName in roleNames)
                    {
                        // التأكد من عدم وجود الصلاحية قبل إنشائها
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            await roleManager.CreateAsync(new IdentityRole(roleName));
                        }
                    }


                    // -------------------------------------------------
                    // Create Default Admin User
                    // -------------------------------------------------

                    var adminEmail = "admin@erp.com";

                    var adminUser =
                        await userManager.FindByEmailAsync(adminEmail);

                    if (adminUser == null)
                    {
                        var newAdmin = new IdentityUser
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            EmailConfirmed = true
                        };


                        var result =
                            await userManager.CreateAsync(
                                newAdmin,
                                "Admin123");


                        if (result.Succeeded)
                        {
                            var roleResult =
                                await userManager.AddToRoleAsync(
                                    newAdmin,
                                    "Admin");

                            if (!roleResult.Succeeded)
                            {
                                foreach (var error in roleResult.Errors)
                                {
                                    Console.WriteLine(
                                        $"Admin role assignment error: {error.Description}");
                                }
                            }
                        }
                        else
                        {
                            foreach (var error in result.Errors)
                            {
                                Console.WriteLine(
                                    $"Admin user creation error: {error.Description}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"An error occurred while seeding Identity data: {ex.Message}");
                }
            }


            // =========================================================
            // Run Application
            // =========================================================

            await app.RunAsync();
        }
    }
}