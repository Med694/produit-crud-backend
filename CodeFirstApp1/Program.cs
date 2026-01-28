using Microsoft.EntityFrameworkCore;
using CodeFirstApp1.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Connexion à la base de données
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// 🔹 Ajouter CORS pour Angular
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL de ton Angular
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 🔹 Ajouter les controllers + JSON (anti boucle)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 🔹 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔹 Pipeline HTTP
app.UseHttpsRedirection();

// 🔹 Activer CORS
app.UseCors();

app.UseAuthorization();

// 🔹 Mapper les controllers API
app.MapControllers();

// 🔹 Servir Angular build
app.UseDefaultFiles();
app.UseStaticFiles();

// 🔹 Redirection vers index.html pour SPA (Angular routing)
app.Use(async (context, next) =>
{
    await next();
    if (context.Response.StatusCode == 404 &&
        !Path.HasExtension(context.Request.Path.Value) &&
        !context.Request.Path.Value.StartsWith("/api"))
    {
        context.Request.Path = "/index.html";
        await next();
    }
});

app.Run();
