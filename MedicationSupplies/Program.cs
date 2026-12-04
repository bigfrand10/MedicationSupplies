using MedicationSupplies.Data;
using MedicationSupplies.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IMedicalSupplyService, MedicalSupplyService>();
builder.Services.AddTransient<IEmailSender, GmailEmailSender>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var defaultUser = new IdentityUser { UserName = "admin@system.com", Email = "admin@system.com" };
        var userExists = await userManager.FindByEmailAsync(defaultUser.Email);

        if (userExists == null)
        {
            var createPowerUser = await userManager.CreateAsync(defaultUser, "AdminPassword123!");
            if (createPowerUser.Succeeded)
            {
                await userManager.AddToRoleAsync(defaultUser, "Admin");
            }
            else
            {
                foreach (var error in createPowerUser.Errors)
                {
                    Console.WriteLine($"SYSTEM ERROR: Could not create Admin - {error.Description}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "SYSTEM FATAL ERROR: An error occurred while seeding the database.");
    }
}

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();