using HybridDiagnostics.Sample.Pages;
using HybridDiagnostics.src;

namespace HybridDiagnostics.Sample
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            diagnosticView.SetService(AppServices.GetRequiredService<DiagnosticService>());
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(SurveyListPage), typeof(SurveyListPage));
            Routing.RegisterRoute(nameof(AddSurveyPage), typeof(AddSurveyPage));
            Routing.RegisterRoute(nameof(SurveyPage), typeof(SurveyPage));
            Routing.RegisterRoute(nameof(DiagnosticsPage), typeof(DiagnosticsPage));
        }
    }
}
