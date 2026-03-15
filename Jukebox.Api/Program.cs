using Jukebox.Api.Repositories.Implementations;
using Jukebox.Api.Repositories.Interfaces;
using Jukebox.Api.Services.Implementations;
using Jukebox.Api.Services.Interfaces;
using Jukebox.Api.Soap;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SoapCore;
using System.Reflection;
using System.ServiceModel.Channels;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// ======================
// Configuração JWT
// ======================
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];
var jwtIssuer = jwtSection["Issuer"];
var jwtAudience = jwtSection["Audience"];

if (string.IsNullOrWhiteSpace(jwtKey))
    throw new InvalidOperationException("JWT Key not configured (section Jwt:Key).");

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

// ======================
// Controllers
// ======================
builder.Services.AddControllers();

// ======================
// Autenticação / Autorização (JWT Bearer)
// ======================
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // em produção: true
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// ======================
// Swagger + XML comments
// ======================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Jukebox Smart Environments API",
        Version = "v1",
        Description = "API para gestão de ambientes inteligentes, coleções de música e integrações IoT."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // ======================
    // Configuração de segurança para JWT Bearer no Swagger
    // ======================
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Introduza o token JWT no formato: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    options.AddSecurityDefinition("Bearer", securityScheme);

    var securityRequirement = new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    };

    options.AddSecurityRequirement(securityRequirement);
});

// ======================
// Repositórios e Serviços
// ======================
builder.Services.AddScoped<IEnvironmentRepository, EnvironmentRepository>();
builder.Services.AddScoped<ICollectionRepository, CollectionRepository>();
builder.Services.AddScoped<IMusicRepository, MusicRepository>();
builder.Services.AddScoped<ICollectionMusicRepository, CollectionMusicRepository>();
builder.Services.AddScoped<IMusicExternalMetadataRepository, MusicExternalMetadataRepository>();
builder.Services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
// SOAP service
builder.Services.AddScoped<IJukeboxSoapService, JukeboxSoapService>();
builder.Services.AddSoapCore();

builder.Services.AddHttpClient<IWeatherService, WeatherService>();

// Serviço de autenticação (JWT)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

// Serviço de envio de emails via SMTP
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Jukebox API v1");
    c.DocumentTitle = "Jukebox Smart Environments - Swagger";
});

// Ao aceder ao URL raiz, redireciona para o Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));


app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// REST controllers
app.MapControllers();

// SOAP endpoint
((IApplicationBuilder)app).UseSoapEndpoint<IJukeboxSoapService>(
    "/soap/jukebox.svc",
    new SoapEncoderOptions
    {
        MessageVersion = MessageVersion.Soap11,
        WriteEncoding = Encoding.UTF8
    },
    SoapSerializer.DataContractSerializer);

app.Run();
