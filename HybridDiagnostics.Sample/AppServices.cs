
namespace HybridDiagnostics.Sample;

public static class AppServices
{
    // Function used for gravving singleton services that are defined the MauiProgram.cs
    public static T GetRequiredService<T>() where T : notnull
    {
        var services = IPlatformApplication.Current?.Services
            ?? throw new InvalidOperationException(
                "Application services are unavailable.");

        return services.GetRequiredService<T>();
    }
}