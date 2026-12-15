using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjektManager.Data;
using ProjektManager.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// logowanie bez potwierdzania maila + role
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// przy starcie: migracje, role, konta testowe, przykładowe kategorie
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // tworzy bazę jeśli jej nie ma

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var rola in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(rola))
            await roleManager.CreateAsync(new IdentityRole(rola));
    }

    // konto administratora
    if (await userManager.FindByEmailAsync("admin@projekty.pl") == null)
    {
        var admin = new IdentityUser { UserName = "admin@projekty.pl", Email = "admin@projekty.pl", EmailConfirmed = true };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, "Admin");
    }

    // zwykły użytkownik
    if (await userManager.FindByEmailAsync("user@projekty.pl") == null)
    {
        var user = new IdentityUser { UserName = "user@projekty.pl", Email = "user@projekty.pl", EmailConfirmed = true };
        await userManager.CreateAsync(user, "User123!");
        await userManager.AddToRoleAsync(user, "User");
    }

    // przykładowe kategorie
    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { Name = "Studia" },
            new Category { Name = "Praca" },
            new Category { Name = "Prywatne" });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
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

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
