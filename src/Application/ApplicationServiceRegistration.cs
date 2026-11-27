using System.Reflection;
using Application.Services.AuthenticatorService;
using Application.Services.AuthService;
using Application.Services.CreditCalculationService;
using Application.Services.UsersService;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Application.Pipelines;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.Localization.Resource.Yaml.DependencyInjection;
using NArchitecture.Core.Mediator.DependencyInjection;
using NArchitecture.Core.Security.DependencyInjection;
using NArchitecture.Core.Security.JWT;

namespace Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        TokenOptions tokenOptions
    )
    {
        Assembly executingAssembly = Assembly.GetExecutingAssembly();

        services.AddMediator(configuration =>
        {
            configuration.RegisterServicesFromAssembly(executingAssembly);
            configuration.AddNArchitecturePipelines();
        });

        services.AddSubClassesOfType(executingAssembly, typeof(BaseBusinessRules));
        services.AddValidatorsFromAssembly(executingAssembly);

        services.AddSingleton(tokenOptions);
        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<IAuthenticatorService, AuthenticatorManager>();
        services.AddScoped<IUserService, UserManager>();
        services.AddSingleton<ICreditCalculationService, CreditCalculationManager>();

        services.AddYamlResourceLocalization();
        services.AddSecurityServices<Guid, int, Guid>(tokenOptions);

        return services;
    }

    public static IServiceCollection AddSubClassesOfType(
        this IServiceCollection services,
        Assembly assembly,
        Type type,
        Func<IServiceCollection, Type, IServiceCollection>? addWithLifeCycle = null
    )
    {
        List<Type> types = assembly.GetTypes().Where(t => t.IsSubclassOf(type) && type != t && !t.IsAbstract).ToList();
        foreach (Type item in types)
        {
            if (addWithLifeCycle is null)
                services.AddScoped(item);
            else
                addWithLifeCycle(services, item);
        }

        return services;
    }
}
