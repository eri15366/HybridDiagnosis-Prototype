using HybridDiagnostics.src;

namespace HybridDiagnostics.Sample.Pages;

public class DiagnosticsPage : ContentPage
{
    public DiagnosticsPage()
    {
        Title = "Diagnostics";

        var view = new DiagnosticView();
        view.SetService(AppServices.GetRequiredService<DiagnosticService>());
        Content = view;
    }
}