using Microsoft.EntityFrameworkCore;
using RutasPractica.Data;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages
builder.Services.AddRazorPages();

// Base de datos SQLite (Entity Framework)
builder.Services.AddDbContext<RutasPracticaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RutasPracticaContext")
        ?? "Data Source=RutasPractica.db"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
