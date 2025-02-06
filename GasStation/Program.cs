using GasStation.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GasStation.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Seed Roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    var roles = new List<ApplicationRole>
    {
        new ApplicationRole { Name = "SuperAdmin", Description = "Access for Stations, Products and Managers." },
        new ApplicationRole { Name = "Manager", Description = "Manage Pumpers and Update products." },
        new ApplicationRole { Name = "Pumper", Description = "Handle fuel dispensing and operations." },
        new ApplicationRole { Name = "Customer", Description = "Access customer-related services and purchases." }
    };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role.Name))
        {
            await roleManager.CreateAsync(role);
        }
    }

    //Seed a default SuperAdmin user
    var superAdmin = await userManager.FindByNameAsync("admin@gasmap");
    if (superAdmin == null)
    {
        var user = new ApplicationUser
        {
            FullName = "Super Admin",
            UserName = "admin@gasmap",
            PhoneNumber = "0910203040"
        };
        var result = await userManager.CreateAsync(user, "SuperAdmin123!");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "SuperAdmin");
        }
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    var roles = new List<ApplicationRole>
    {
        new ApplicationRole { Name = "SuperAdmin", Description = "Access for Stations, Products and Managers." },
        new ApplicationRole { Name = "Manager", Description = "Manage Pumpers and Update products." },
        new ApplicationRole { Name = "Pumper", Description = "Handle fuel dispensing and operations." },
        new ApplicationRole { Name = "Customer", Description = "Access customer-related services and purchases." }
    };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role.Name))
        {
            await roleManager.CreateAsync(role);
        }
    }

    // Seed a default SuperAdmin user
    var superAdmin = await userManager.FindByNameAsync("admin@gasmap");
    if (superAdmin == null)
    {
        var user = new ApplicationUser
        {
            FullName = "Super Admin",
            UserName = "admin@gasmap",
            PhoneNumber = "0910203040"
        };
        var result = await userManager.CreateAsync(user, "SuperAdmin123!");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "SuperAdmin");
        }
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Station}/{action=StationsList}/{id?}")
    .WithStaticAssets();

app.Run();