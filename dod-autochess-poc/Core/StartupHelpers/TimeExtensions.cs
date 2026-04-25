using dod_autochess_poc.Core.Time;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace dod_autochess_poc.Core.StartupHelpers;

public static class TimeExtensions
{
    public static IHostApplicationBuilder AddTimeManager(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<TimeManager>();
        builder.Services.AddSingleton<ITime>(p => p.GetRequiredService<TimeManager>());
        
        return builder;
    }
}