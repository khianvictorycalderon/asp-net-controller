using DotNetEnv;
var builder = WebApplication.CreateBuilder(args);
Env.Load();

// CORS origins, separated by commas
var origins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")
    ?.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
   options.AddPolicy("CorsPolicy", policy =>
   {
       policy.WithOrigins(origins)
        .AllowAnyHeader()
        .AllowAnyMethod();
   });
});

// Add this for controllers
builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("CorsPolicy");

// Map controllers
app.MapControllers();

app.Run();