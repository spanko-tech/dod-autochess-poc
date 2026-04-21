using System.Reflection;
using dod_autochess_poc.Core.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace dod_autochess_poc.Core.StartupHelpers;

public static class ComponentExtensions
{
    public static IHostApplicationBuilder AddComponentRegistry(this IHostApplicationBuilder builder)
    {
        var componentTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsValueType && typeof(IComponent).IsAssignableFrom(t));

        ComponentRegistry registry = new ComponentRegistry();
        
        foreach (var type in componentTypes)
        {
            var storeType = typeof(ComponentStore<>).MakeGenericType(type);
            var store = Activator.CreateInstance(storeType, builder.Configuration) as IComponentStore;
            registry.Register(type, store);
        }
        builder.Services.AddSingleton(registry);
        return builder;
    }
}