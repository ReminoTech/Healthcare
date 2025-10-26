using FluentValidation;
using FluentValidation.AspNetCore;
using Healthcare.Api.Contracts;
using Healthcare.Application.Services;
using Healthcare.Application.Validation;
using Healthcare.Domain.Repositories;
using Healthcare.Infrastructure.Data;
using Healthcare.Infrastructure.Repositories;
using Healthcare.Infrastructure.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serilog ----------
builder.Host.UseSerilog((ctx, lc) =>
    lc.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

// EF Core
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseInMemoryDatabase("TestDb"));   // <- only provider in tests
}
else
{
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"))); // <- only provider in dev/prod
}


// ---------- DI ----------
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// ---------- Controllers & Validation ----------
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<AppointmentDtoValidator>();

// ---------- Swagger (with Bearer) ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Healthcare API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT}"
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

// ---------- JWT AuthN/Z ----------
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;
var jwtKey = builder.Configuration["Jwt:Key"]!;
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero
            // RoleClaimType = ClaimTypes.Role; // default is fine; set explicitly if you receive "role" claim type
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Example reusable policy if you need it:
    options.AddPolicy("CanWriteAppointments", p => p.RequireRole("Admin", "Clerk"));
});

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ---------- Seed ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!app.Environment.IsEnvironment("Testing"))        // <-- avoid double seeds in tests
        await DbSeeder.SeedAsync(db);
}


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ---------- DEV-ONLY token endpoint (accepts roles) ----------
app.MapPost("/auth/token", (LoginDto login) =>
{
    if (string.IsNullOrWhiteSpace(login.Username))
        return Results.BadRequest(new { error = "Username required" });

    var roles = (login.Roles is { Length: > 0 }) ? login.Roles! : new[] { "Viewer" };

    var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, login.Username),
        new(ClaimTypes.Name, login.Username)
    };
    foreach (var r in roles)
        claims.Add(new Claim(ClaimTypes.Role, r));

    var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: jwtIssuer,
        audience: jwtAudience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: creds);

    var jwt = new JwtSecurityTokenHandler().WriteToken(token);
    return Results.Ok(new { access_token = jwt });
}).AllowAnonymous();

// Optional: who-am-I probe for testing in Swagger
app.MapGet("/auth/me", (ClaimsPrincipal user) =>
{
    var name = user.Identity?.Name ?? "(anonymous)";
    var roles = user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value);
    return Results.Ok(new { name, roles });
}).RequireAuthorization();

app.Run();
public partial class Program { } // enables WebApplicationFactory<Program>
