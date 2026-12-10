using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString!));

    //14.4
    builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login.html";
});
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
    builder.Services.AddAuthorization();
//-----
var app = builder.Build();

//check database connection
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    if (await dbContext.Database.CanConnectAsync())
    {
        Console.WriteLine("MySQL Database Connected Successfully!");
    }
    else
    {
        Console.WriteLine("Database Connection Failed!");
    }
}
// Create roles and Manager account
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Manager", "TeamMember" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var email = "manager@example.com";

    var manager = await userManager.FindByEmailAsync(email);

    if (manager == null)
    {
        manager = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(
            manager, "Manager@123");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(manager, "Manager");
        }
        else
        {
            throw new Exception(string.Join(
                ", ", result.Errors.Select(e => e.Description)));
        }
    }
}

app.UseAuthentication();
app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

// Handle Login
app.MapPost("/login", async (
    HttpContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) =>
{
    var form = await context.Request.ReadFormAsync();

    var email = form["email"].ToString();
    var password = form["password"].ToString();

    var user = await userManager.FindByEmailAsync(email);

    if (user != null)
    {
        var result = await signInManager.PasswordSignInAsync(
            user, password, false, false);

        if (result.Succeeded)
        {
            return Results.Redirect("/home");
        }
    }

    return Results.Content(
        "Invalid email or password. <a href='/login.html'>Try again</a>",
        "text/html");
});

// Protected Home
app.MapGet("/home", (HttpContext context) =>
{
    var email = context.User.Identity?.Name;

    return Results.Content(
        $"<h2>Welcome {System.Net.WebUtility.HtmlEncode(email)}</h2>" +
        "<form method='post' action='/logout'>" +
        "<button type='submit'>Logout</button></form>",
        "text/html");
}).RequireAuthorization();

// Logout
app.MapPost("/logout", async (
    SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login.html");
}).RequireAuthorization();

app.Run();