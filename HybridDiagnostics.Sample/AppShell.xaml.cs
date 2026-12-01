namespace HybridDiagnostics.Sample
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(SurveyListPage), typeof(SurveyListPage));
            Routing.RegisterRoute(nameof(AddSurveyPage), typeof(AddSurveyPage));
        }
    }
}
