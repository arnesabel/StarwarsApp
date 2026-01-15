using StarWars.Web.Components;
using Microsoft.EntityFrameworkCore;
using StarWars.Infrastructure.Data;
using StarWars.Domain.Repositories;
using StarWars.Infrastructure.Data.Repositories;
using StarWars.Infrastructure.Authentication.Repositories;
using StarWars.Application.Starships.Interfaces;
using StarWars.Application.Starships.Services;
using StarWars.Infrastructure.Starships.External;
using StarWars.Application.Authentication.Interfaces;
using StarWars.Application.Authentication.Services;
using StarWars.Infrastructure.Authentication.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add DbContext
builder.Services.AddDbContext<StarWarsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=starwars.db"));

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Register authentication services
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Register Starships feature services
builder.Services.AddHttpClient<IStarWarsApiClient, StarWarsApiClient>(client =>
{
    client.BaseAddress = new Uri("https://swapi.tech/api/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddScoped<IStarshipService, StarshipService>();

var app = builder.Build();

// Seed database with default user
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StarWarsDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    var seeder = new DatabaseSeeder(context, passwordHasher);
    await seeder.SeedAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
