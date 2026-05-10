using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using HotelBookingAPI.Data;
using HotelBookingAPI.Helpers;
using HotelBookingAPI.Services;
using HotelBookingAPI.Modules.Hotel.CacheManagers;
using HotelBookingAPI.Modules.Hotel.Data.Repositories;
using HotelBookingAPI.Modules.Hotel.Data.Seed;
using HotelBookingAPI.Modules.Hotel.Services;
using HotelBookingAPI.Modules.Room.CacheManagers;
using HotelBookingAPI.Modules.Room.Data.Repositories;
using HotelBookingAPI.Modules.Room.Data.Seed;
using HotelBookingAPI.Modules.Room.Services;
using HotelBookingAPI.Modules.Booking.CacheManagers;
using HotelBookingAPI.Modules.Booking.Data.Repositories;
using HotelBookingAPI.Modules.Booking.Services;
using HotelBookingAPI.Modules.Review.CacheManagers;
using HotelBookingAPI.Modules.Review.Data.Repositories;
using HotelBookingAPI.Modules.Review.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Database (Postgres / Supabase)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Auth (unchanged)
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<AuthService>();

// Hotel module
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<HotelCacheManager>();

// Room module
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<RoomCacheManager>();

// Booking module
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<BookingCacheManager>();

// Review module
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ReviewCacheManager>();

// AutoMapper — picks up every Profile in this assembly
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// FluentValidation — picks up every AbstractValidator<T> in this assembly
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddFluentValidationAutoValidation();

// In-memory caching used by *CacheManager classes
builder.Services.AddMemoryCache();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hotel Booking API - India",
        Version = "v1",
        Description = "REST API for hotel booking platform across India"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Enter: Bearer {your_token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// CORS - allow frontend access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Run module seeders on startup (dev convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await HotelSeed.SeedAsync(db);
    await RoomSeed.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel Booking API v1");
        c.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
