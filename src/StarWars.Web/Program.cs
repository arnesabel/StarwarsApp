using StarWars.Web.Components;
using Microsoft.EntityFrameworkCore;
using StarWars.Infrastructure.Data;
using StarWars.Domain.Repositories;
using StarWars.Infrastructure.Data.Repositories;
using StarWars.Application.Starships.Interfaces;
using StarWars.Application.Starships.Services;
using StarWars.Infrastructure.Starships.External;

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
builder.Services.AddScoped<IOtpRepository, OtpRepository>();

// Register Starships feature services
builder.Services.AddHttpClient<IStarWarsApiClient, StarWarsApiClient>(client =>
{
    client.BaseAddress = new Uri("https://swapi.tech/api/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddScoped<IStarshipService, StarshipService>();

var app = builder.Build();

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
