using Microsoft.EntityFrameworkCore;
using TP7CleanArch.Infrastructure;
using TP7CleanArch.Application;
using TP7CleanArch.Domain.Interfaces;
using TP7CleanArch.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- DbContext ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// --- Repositories ---
builder.Services.AddScoped<IFilmRepository, FilmRepository>();
builder.Services.AddScoped<IAvisRepository, AvisRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();

// --- Services Application ---
builder.Services.AddScoped<AjouterAvisService>();
builder.Services.AddScoped<ObtenirFilmsFavorisService>();

// --- MVC ---
builder.Services.AddControllersWithViews();

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Seed Data ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        SeedData.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Une erreur s'est produite lors du seed de la BD.");
    }
}

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    // Redirige la racine vers Film/Index
    endpoints.MapGet("/", context =>
    {
        context.Response.Redirect("/Film/Index");
        return Task.CompletedTask;
    });

    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Film}/{action=Index}/{id?}");
});

app.Run();
