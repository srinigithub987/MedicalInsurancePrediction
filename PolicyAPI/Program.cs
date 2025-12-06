using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PolicyApi.Entity.Interfaces;
using PolicyApi.Entity.Models;
using PolicyApi.Infrasructure.Data;
using PolicyApi.Infrasructure.Repository;
using PolicyApi.Infrasructure.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Bind Jwt settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

//DB Connection
var connString = builder.Configuration.GetConnectionString("PolicyDBConnn");
builder.Services.AddDbContext<PolicyDbContext>(options =>
    options.UseSqlServer(connString));

// Add services to the container.
builder.Services.AddScoped<IGenericRepository<Questionnaire>, GenericRepository<Questionnaire>>();
builder.Services.AddScoped<IGenericRepository<PolicySuggession>, GenericRepository<PolicySuggession>>();

// Register token service
//builder.Services.AddSingleton<ITokenService, TokenService>();

// Add authentication with JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // true in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

//Add Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();