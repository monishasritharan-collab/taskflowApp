using api.Application.Auth;
using api.Infrastructure.Persistance;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers (API endpoints)
builder.Services
    .AddControllers()
    .AddJsonOptions(_ => { });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<api.Application.Auth.Validators.UserRequestValidator>();

builder.Services.AddScoped<IAuthService, AuthService>();


// Swagger / OpenAPI (API documentation UI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registering DB services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Swagger in Development only
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP -> HTTPS (optional; can keep or remove)
app.UseHttpsRedirection();

// Authorization middleware (we’ll add auth soon; safe to keep)
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Simple root endpoint so clicking the base URL doesn’t show 404
app.MapGet("/", () => "API is running ✅");

// DB check endpoint (confirms Postgres connection)
app.MapGet("/db-check", async (AppDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    return Results.Ok(new { canConnect });
});

app.MapGet("/users/count", async (AppDbContext db) =>
{
    var count = await db.Users.CountAsync();
    return Results.Ok(new { count });
});

app.Run();
