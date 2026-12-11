
using CommunityToolkit.Mvvm.Input;
using HybridDiagnostics.Sample.Pages;
using HybridDiagnostics.Sample.Web;
using HybridDiagnostics.src;
using DiagnosticPhase = HybridDiagnostics.src.Phase;

namespace HybridDiagnostics.Sample;

public partial class MainPage : ContentPage
{
    //[ObservableProperty]
    public string SurveyName { get; set; } = "";

    private readonly DiagnosticBridge diagnosticBridge;

    private readonly DiagnosticService diagnosticService;
    private int lastSeenLogNumber;
    private bool watchingDiagnostics;

    public MainPage()
    {
        InitializeComponent();

        diagnosticBridge = IPlatformApplication.Current?.Services.GetRequiredService<DiagnosticBridge>() ?? throw new InvalidOperationException("Application services unavailable.");

        diagnosticService = AppServices.GetRequiredService<DiagnosticService>();

        BindingContext = this;

        var receiver = AppServices.GetRequiredService<WebMessageReceiver>();

    

        receiver.MessageHandler = ReceiveMessageAsync;

        // The invocation generator needs an explicit type for the XAML-generated control.
        HybridWebView webView = hybridWebView;

        // Handler changed means WebView has been found?
        #if WINDOWS && DEBUG
        webView.HandlerChanged += OpenDevToolsOnFirstNavigation;
        #endif

        webView.SetInvokeJavaScriptTarget<IWebMessageReceiver>(receiver, WebJsonContext.Default);
    }


    public Task ReceiveMessageAsync(string message)
    {
        return Dispatcher.DispatchAsync(() => webMessageLabel.Text = message);
    }

    [RelayCommand]
    private async Task SendSurveyNameToWebAsync()
    {
        await diagnosticBridge.InvokeJavaScriptTrackedAsync(
            "showSurveyName",
            [SurveyName],
            [WebJsonContext.Default.String],
            hybridWebView);
    }

    // Commands for navigating in the web - Called on by native .NET code
    [RelayCommand]
    private async Task WebBackAsync()
    {
        await PerformWebNavigationAsync("back");
    }

    [RelayCommand]
    private async Task WebNextAsync()
    {
        await PerformWebNavigationAsync("next");
    }

    private async Task PerformWebNavigationAsync(string action)
    {
        await diagnosticBridge.InvokeJavaScriptTrackedAsync(
            "navigateWebScreen",
            [action],
            [WebJsonContext.Default.String],
            hybridWebView);
    }

    [RelayCommand]
    private async Task FocusWeb()
    {
        if (!hybridWebView.Focus())
        {
            throw new InvalidOperationException("The WebView could not receive native focus.");
        }

        await diagnosticBridge.InvokeJavaScriptTrackedAsync("focusSurveyNote", [], [], hybridWebView);
    }

    [RelayCommand]
    private async Task TestJsErrorCallAsync()
    {
        try
        {
            await diagnosticBridge.InvokeJavaScriptTrackedAsync("throwTestJSErrorAsync", [], [], hybridWebView);

        } catch (Exception)
        {
            // To add exception details to the diagnostic report, we need to rethrow the exception so that it is caught by the global exception handler.
        }

    }

    [RelayCommand]
    private async Task TestSlowCallAsync()
    {
        try
        {
            await diagnosticBridge.InvokeJavaScriptTrackedAsync("TestJSLongFunction", [], [], hybridWebView);
        }
        catch (Exception)
        {
        }
    }

    // Check if WebView 2 and then OpenDevTools when Navigation begins (web view begins loading page)
#if WINDOWS && DEBUG
    private void OpenDevToolsOnFirstNavigation(object? sender, EventArgs e)
    {
        if (sender is HybridWebView webView && webView.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.WebView2 platformView)
        {
            platformView.NavigationStarting += OpenOnce;
        }

        static void OpenOnce(
            Microsoft.UI.Xaml.Controls.WebView2 view,
            Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs args)
        {
            view.NavigationStarting -= OpenOnce;
            view.CoreWebView2.OpenDevToolsWindow();
        }
    }
#endif

    protected override void OnAppearing()
    {
        base.OnAppearing();

        lastSeenLogNumber = diagnosticService.Events.LastOrDefault()?.LogNumber ?? 0;
        demoStatusLabel.IsVisible = false;
        watchingDiagnostics = true;
        diagnosticService.EventsChanged += OnDiagnosticEventsChanged;
    }

    protected override void OnDisappearing()
    {
        watchingDiagnostics = false;
        diagnosticService.EventsChanged -= OnDiagnosticEventsChanged;

        base.OnDisappearing();
    }

    private async void OnDiagnosticEventsChanged(object? sender, EventArgs e)
    {
        await Dispatcher.DispatchAsync(() =>
        {
            if (!watchingDiagnostics)
            {
                return;
            }

            var events = diagnosticService.Events;
            if (events.Count == 0)
            {
                demoStatusLabel.IsVisible = false;
                return;
            }

            var failure = events.LastOrDefault(entry =>
                entry.LogNumber > lastSeenLogNumber && entry.DiagnosticPhase == DiagnosticPhase.Failed);

            lastSeenLogNumber = events[^1].LogNumber;

            if (failure is not null)
            {
                demoStatusLabel.Text =
                    $"{failure.Source} · {failure.Operation} — Failed. See diagnostics.";
                demoStatusLabel.IsVisible = true;
            }
        });
    }

    private async void OpenDiagnosticsOnClick(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DiagnosticsPage));
    }
}
