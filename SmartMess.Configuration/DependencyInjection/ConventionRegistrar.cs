using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace SmartMess.Configuration.DependencyInjection;

public static class ConventionRegistrar
{
    /// <summary>Registers every class of the assembly that implements an interface with its own name, such as BazarService and IBazarService.</summary>
    public static void AddByConvention(this IServiceCollection services, Assembly assembly)
    {
        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false, IsPublic: true, IsGenericTypeDefinition: false }))
            if (type.GetInterfaces().FirstOrDefault(i => i.Assembly == assembly && i.Name == $"I{type.Name}") is { } contract)
                services.AddScoped(contract, type);
    }
}
