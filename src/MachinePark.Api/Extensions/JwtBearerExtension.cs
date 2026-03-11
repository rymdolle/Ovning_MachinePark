using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MachinePark.Api.Extensions;

public static class JwtBearerExtension
{
    extension(IServiceCollection services)
    {
        public void AddJwtBearerAuthentication(IConfiguration configuration)
        {
            var jwtConfig = configuration.GetSection("Jwt");

            using var httpClient = new HttpClient();
            var jwksJson = httpClient.GetStringAsync(jwtConfig["JwksUrl"]).Result;
            var signingKeys = new JsonWebKeySet(jwksJson).GetSigningKeys();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var issuer = jwtConfig["Issuer"];
                    var audience = jwtConfig["Audience"];
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = issuer is not null,
                        ValidIssuer = issuer,
                        ValidateAudience = audience is not null,
                        ValidAudience = audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKeys = signingKeys,
                    };
                });
        }
    }
}
