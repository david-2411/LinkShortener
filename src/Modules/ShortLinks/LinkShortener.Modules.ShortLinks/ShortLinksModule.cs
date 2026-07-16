using Microsoft.Extensions.DependencyInjection;

namespace LinkShortener.Modules.ShortLinks;

public static class ShortLinksModule
{
    public static IServiceCollection AddShortLinksModule(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services;
    }
}