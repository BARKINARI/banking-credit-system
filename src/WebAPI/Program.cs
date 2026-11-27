using Application;
using Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NArchitecture.Core.CrossCuttingConcerns.Exception.WebApi.Extensions;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Configurations;
using NArchitecture.Core.Localization.WebApi;
using NArchitecture.Core.Mailing;
using NArchitecture.Core.Persistence.WebApi;
using NArchitecture.Core.Security.Encryption;
using NArchitecture.Core.Security.JWT;
using NArchitecture.Core.Security.WebApi.Swagger.Extensions;
using Persistence;
using Persistence.Seeds;
using Swashbuckle.AspNetCore.SwaggerUI;
using WebAPI;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

MailSettings mailSettings =
    builder.Configuration.GetSection("MailSettings").Get<MailSettings>()
    ?? throw new InvalidOperationException("MailSettings section cannot found in configuration.");
FileLogConfiguration fileLogConfiguration =
    builder.Configuration.GetSection("SeriLogConfigurations:FileLogConfiguration").Get<FileLogConfiguration>()
    ?? throw new InvalidOperationException("FileLogConfiguration section cannot found in configuration.");
TokenOptions tokenOptions =
    builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>()
    ?? throw new InvalidOperationException("TokenOptions section cannot found in configuration.");

builder.Services.AddApplicationServices(tokenOptions);
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddInfrastructureServices(mailSettings, fileLogConfiguration);

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = tokenOptions.Issuer,
            ValidAudience = tokenOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
        };
    });

string? redisConnection = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrWhiteSpace(redisConnection))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "BankingCreditSystem:";
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

WebApiConfiguration webApiConfiguration =
    builder.Configuration.GetSection("WebAPIConfiguration").Get<WebApiConfiguration>()
    ?? throw new InvalidOperationException("WebAPIConfiguration section cannot found in configuration.");

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(policy =>
        policy.WithOrigins(webApiConfiguration.AllowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()
    )
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "BankingCreditSystem API",
            Version = "v1",
            Description = "Clean Architecture + CQRS Banking Credit System API built on nArchitecture 2.0 (.NET 10)."
        }
    );
    opt.AddSecurityDefinition(
        name: BearerSecurityRequirementOperationFilter.SecuritySchemeName,
        securityScheme: new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "JWT Authorization header using the Bearer scheme. Enter your JWT token below."
        }
    );
    opt.OperationFilter<BearerSecurityRequirementOperationFilter>();
});

WebApplication app = builder.Build();

app.ConfigureCustomExceptionMiddleware();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.DocExpansion(DocExpansion.None);
    });
}

app.UseDbMigrationApplier();

AdminSeedOptions? adminSeed = app.Configuration.GetSection("AdminSeed").Get<AdminSeedOptions>();
if (adminSeed is { Enabled: true } && !string.IsNullOrWhiteSpace(adminSeed.Email) && !string.IsNullOrWhiteSpace(adminSeed.Password))
{
    using IServiceScope scope = app.Services.CreateScope();
    AdminUserSeeder seeder = scope.ServiceProvider.GetRequiredService<AdminUserSeeder>();
    await seeder.SeedAsync(adminSeed.Email, adminSeed.Password);
}

app.UseResponseLocalization();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

app.Run();
