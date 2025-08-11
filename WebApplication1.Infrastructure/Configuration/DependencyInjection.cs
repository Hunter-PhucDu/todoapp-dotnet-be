using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Application.Common.Interfaces;
using WebApplication1.Application.Products;
using WebApplication1.Infrastructure.Identity;
using WebApplication1.Infrastructure.Persistence;
using WebApplication1.Infrastructure.Repositories;
using WebApplication1.Infrastructure.Products;

namespace WebApplication1.Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection") ??
                               "Server=localhost;Database=clean_api;User Id=root;Password=yourpassword;";

        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseMySql(connectionString, serverVersion, mySql =>
            {
                mySql.EnableRetryOnFailure(5);
            }));

        services
            .AddIdentityCore<IdentityUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

    services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));
    var jwt = new JwtSettings();
    config.GetSection(JwtSettings.SectionName).Bind(jwt);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret ?? "super_secret_key_change_me"));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = key
            };
        });

        services.AddAuthorization();

    services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
    services.AddScoped<IProductService, ProductService>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
