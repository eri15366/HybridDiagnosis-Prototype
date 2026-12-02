using Microsoft.Extensions.DependencyInjection;

namespace HybridDiagnostics.Sample;

public static class AppServices
{
    public static T GetRequiredService<T>() where T : notnull
    {
        var services = IPlatformApplication.Current?.Services
            ?? throw new InvalidOperationException(
                "Application services are unavailable.");

        return services.GetRequiredService<T>();
    }
}