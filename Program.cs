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

            var connectionString =
                builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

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

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddScoped<ISalesService, SalesService >();

            builder.Services.AddScoped<IPurchaseService, PurchaseService>();

            builder.Services.AddScoped<ISalesReturnService, SalesReturnService>();

            builder.Services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();

            var app = builder.Build();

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

            app.MapRazorPages();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            using (var scope = app.Services.CreateScope())
            {
                var context =
                    scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();

            context.Database.Migrate();
// Seed default customer if none exists.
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
// Seed default category if none exists.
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
// Seed default products if none exist.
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
// Seed default supplier if none exists.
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

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                try
                {
                    var userManager =
                        services.GetRequiredService<UserManager<IdentityUser>>();

                    var roleManager =
                        services.GetRequiredService<RoleManager<IdentityRole>>();
// Provision default application roles.
string[] roleNames = { "Admin", "Sales", "Purchases", "Storekeeper" };

                    foreach (var roleName in roleNames)
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            await roleManager.CreateAsync(new IdentityRole(roleName));
                        }
                    }
// Provision default administrator account.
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

            await app.RunAsync();
        }
    }
}