using Blazored.Toast;
using Microsoft.EntityFrameworkCore;
using P1_AP1_RonnelDeLaCruz.Components;
using P1_AP1_RonnelDeLaCruz.Services;
using RegistroHuacales.DAL;
using RegistroHuacales.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("SqliteConnection");

builder.Services.AddDbContext<Contexto>(options =>options.UseSqlite(connectionString));
builder.Services.AddScoped<EntradasHuacalesService>();
builder.Services.AddScoped<EntradasService>();
builder.Services.AddScoped<TiposService>();
builder.Services.AddBlazoredToast();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();