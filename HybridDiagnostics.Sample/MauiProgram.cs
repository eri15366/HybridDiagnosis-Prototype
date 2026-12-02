using HybridDiagnostics.Sample.Data;
using HybridDiagnostics.src;
using Microsoft.Extensions.Logging;

namespace HybridDiagnostics.Sample
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<SurveyDatabase>();
            builder.Services.AddSingleton<AddSurveyViewModel>();
            builder.Services.AddTransient<SurveyListPage>();
            builder.Services.AddTransient<AddSurveyPage>();

            builder.Services.AddSingleton<DiagnosticService>();
            builder.Services.AddTransient<DiagnosticBridge>();

#if DEBUG
            builder.Logging.AddDebug();
            builder.Logging.AddFilter("HybridDiagnostics", LogLevel.Debug);
#endif

            return builder.Build();
        }
    }
}
