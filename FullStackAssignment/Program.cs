using QuestPDF.Infrastructure;
using FullStackAssignment.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FullStackAssignment.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

#region Database
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Services
builder.Services.AddScoped<IAuthService, AuthService>();
#endregion

#region JWT Authentication
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
Console.WriteLine($"[DEBUG] Jwt Key length: {builder.Configuration["Jwt:Key"]?.Length}");
Console.WriteLine($"[DEBUG] JWT KEY VALUE: {builder.Configuration["Jwt:Key"]}");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var rawAuth = context.Request.Headers["Authorization"].FirstOrDefault();
            Console.WriteLine($"[JwtEvents] OnMessageReceived Header: {rawAuth ?? "<null>"}");

            if (!string.IsNullOrEmpty(rawAuth))
            {
                // ????? ?????? ?????? ??? (???? ?? ????? Encoding)
                rawAuth = rawAuth
                    .Replace("\r", "")
                    .Replace("\n", "")
                    .Replace("\t", "")
                    .Replace("?", "") // BOM
                    .Replace("\u200B", "") // zero width space
                    .Replace("\u200E", "") // LTR mark
                    .Replace("\u200F", "") // RTL mark
                    .Trim();

                // ??????? ??? ????? ??? ???? Bearer
                if (rawAuth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    rawAuth = rawAuth.Substring("Bearer ".Length).Trim();

                // ????? ??? ???? 2 ???? ???? JWT
                if (rawAuth.Count(c => c == '.') == 2)
                {
                    context.Token = rawAuth;
                    Console.WriteLine($"[JwtEvents] ? Token extracted cleanly: {rawAuth}");
                }
                else
                {
                    Console.WriteLine($"[JwtEvents] ?? Invalid JWT format (no dots): {rawAuth}");
                    context.Token = null;
                }
            }
            else if (context.Request.Query.TryGetValue("access_token", out var tokenFromQuery))
            {
                context.Token = tokenFromQuery;
                Console.WriteLine("[JwtEvents] ? Token extracted from query string");
            }

            return Task.CompletedTask;
        },



        OnTokenValidated = context =>
        {
            Console.WriteLine("[JwtEvents] ? OnTokenValidated - token validated OK");
            var name = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            var id = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine($"[JwtEvents] Claims: name={name}, id={id}");
            return Task.CompletedTask;
        },

        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"[JwtEvents] ? OnAuthenticationFailed: {context.Exception?.GetType().Name}: {context.Exception?.Message}");
            return Task.CompletedTask;
        }
    };
});
#endregion

builder.Services.AddAuthorization();

#region Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FullStackAssignment API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter your JWT token below (?? include the word 'Bearer ' before the token)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
#endregion

#region QuestPDF License
QuestPDF.Settings.License = LicenseType.Community;
#endregion

var app = builder.Build();

#region Middleware
app.Use(async (context, next) =>
{
    // ? ????? swagger requests ???? ?????? ?? JwtBearer
    var path = context.Request.Path.Value;
    if (path != null && (path.Contains("swagger") || path.Contains("favicon")))
    {
        await next();
        return;
    }

    await next();
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
#endregion

app.Run();
