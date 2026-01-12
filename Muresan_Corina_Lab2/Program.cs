using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Muresan_Corina_Lab2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Books");
    options.Conventions.AllowAnonymousToPage("/Books/Index");
    options.Conventions.AllowAnonymousToPage("/Books/Details");
    options.Conventions.AllowAnonymousToPage("/Publishers/Index");
    options.Conventions.AllowAnonymousToPage("/Publishers/Details");
    options.Conventions.AuthorizePage("/Publishers/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/Publishers/Edit", "AdminPolicy");
    options.Conventions.AuthorizePage("/Publishers/Delete", "AdminPolicy");

    options.Conventions.AllowAnonymousToPage("/Categories/Index");
    options.Conventions.AllowAnonymousToPage("/Categories/Details");
    options.Conventions.AuthorizePage("/Categories/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/Categories/Edit", "AdminPolicy");
    options.Conventions.AuthorizePage("/Categories/Delete", "AdminPolicy");
});
builder.Services.AddDbContext<Muresan_Corina_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Muresan_Corina_Lab2Context")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Muresan_Corina_Lab2Identity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Muresan_Corina_Lab2Context>();
    await DbSeeder.SeedAllAsync(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Muresan_Corina_Lab2Context>();
    await DbSeeder.SeedAllAsync(db);
}
app.Run();
