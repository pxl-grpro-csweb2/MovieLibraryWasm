using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MovieLibrary.Api.Endpoints;
using MovieLibrary.Application.Repositories;
using MovieLibrary.Application.Services;
using MovieLibrary.Infrastructure.Data;
using MovieLibrary.Infrastructure.Repositories;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter your JWT token (without 'Bearer ' prefix)."
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// EF Core InMemory for demo
builder.Services.AddDbContext<MovieLibraryDbContext>(options =>
    options.UseInMemoryDatabase("MovieLibraryDb"));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();

//TODO: JWT authentication
// JWT Bearer authentication validated against Duende IdentityServer
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://localhost:5001";
        options.Audience = "movielibrary.api";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
        
        // Add this to help debug the token claims
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var claims = context.Principal?.Claims.Select(c => $"{c.Type}: {c.Value}");
                Console.WriteLine("Token Claims: " + string.Join(", ", claims ?? Array.Empty<string>()));
                return Task.CompletedTask;
            }
        };
    });

//TODO: Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AuthenticatedUserPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
    });
    options.AddPolicy("AdminPolicy", policy =>
    {
        policy.RequireRole("admin");
    });
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedClients", policy =>
    {
        policy.WithOrigins(
                "https://localhost:5003",  // existing MVC client
                "https://localhost:5004")  // new Blazor WASM client
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Seed the in-memory database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MovieLibraryDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowedClients");

//TODO: Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapGenreEndpoints();
app.MapMovieEndpoints();
app.MapGet("/user", (IHttpContextAccessor httpContextAccessor) =>
{
    return httpContextAccessor?.HttpContext?.User.HasClaim("role", "admin");
});

app.Run();
