using System.Text;
using GamerGear.API.Initialization;
using GamerGear.API.Middleware;
using GamerGear.API.Security;
using GamerGear.Application.Interfaces;
using GamerGear.Application.Services;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using GamerGear.Infrastructure.Repositories;
using GamerGear.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURATION
// ==========================================

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Hiányzó DefaultConnection.");

var issuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Hiányzó JWT issuer.");

var audience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Hiányzó JWT audience.");

var secret = builder.Configuration["Jwt:Key"] ?? string.Empty;

if (Encoding.UTF8.GetByteCount(secret) < 32)
    throw new InvalidOperationException(
        "A Jwt:Key legalább 32 véletlen bájt legyen. Lásd README.");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

var expiry = builder.Configuration.GetValue<int>("Jwt:ExpiryMinutes", 30);

if (expiry is < 1 or > 60)
    throw new InvalidOperationException(
        "A token lejárata 1–60 perc legyen.");

// ==========================================
// DATABASE
// ==========================================

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// ==========================================
// DEPENDENCY INJECTION
// ==========================================

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();

builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();

builder.Services.AddScoped<IJwtTokenGenerator>(_ =>
    new JwtTokenGenerator(issuer, audience, key, expiry));

// ==========================================
// CONTROLLERS
// ==========================================

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()
    )
);

// ==========================================
// CORS
// ==========================================

builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(
                builder.Configuration.GetSection("Cors:Origins")
                    .Get<string[]>() ?? ["http://localhost:5173"]
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
    )
);

// ==========================================
// EXCEPTION HANDLING
// ==========================================

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// ==========================================
// SWAGGER
// ==========================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GamerGear API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Csak a token értékét illeszd be."
    });

    options.OperationFilter<BearerOperationFilter>();
});

// ==========================================
// JWT AUTHENTICATION
// ==========================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

// ==========================================
// BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// EXCEPTION HANDLING
// ==========================================

app.UseExceptionHandler();

// ==========================================
// HTTPS
// ==========================================

// if (!app.Environment.IsDevelopment())
// {
//     app.UseHttpsRedirection();
// }

// ==========================================
// SWAGGER
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==========================================
// VUE FRONTEND - STATIC FILES
// ==========================================

// Vue index.html és egyéb statikus fájlok
app.UseDefaultFiles();
app.UseStaticFiles();

// ==========================================
// CORS
// ==========================================

app.UseCors("Frontend");

// ==========================================
// AUTHENTICATION & AUTHORIZATION
// ==========================================

app.UseAuthentication();
app.UseAuthorization();

// ==========================================
// API CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// VUE ROUTER FALLBACK
// ==========================================

// Ha egy Vue útvonalat nyitunk meg,
// a Vue index.html töltődjön be.
app.MapFallbackToFile("index.html");

// ==========================================
// DATABASE MIGRATIONS
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();
}

// ==========================================
// INITIALIZE ADMIN & PRODUCTS
// ==========================================

await AdminInitializer.InitializeAsync(app.Services, app.Configuration);

await ProductSeeder.InitializeAsync(app.Services);

// ==========================================
// RUN APPLICATION
// ==========================================

app.Run();
