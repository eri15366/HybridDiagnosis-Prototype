
using CommunityToolkit.Mvvm.Input;
using HybridDiagnostics.Sample.Web;
using HybridDiagnostics.src;

namespace HybridDiagnostics.Sample;

public partial class MainPage : ContentPage
{
    //[ObservableProperty]
    public string SurveyName { get; set; } = "";

    private readonly DiagnosticBridge diagnosticBridge;

    public MainPage()
    {
        InitializeComponent();

        diagnosticBridge = IPlatformApplication.Current?.Services.GetRequiredService<DiagnosticBridge>() ?? throw new InvalidOperationException("Application services unavailable.");


        BindingContext = this;

        var receiver = AppServices.GetRequiredService<WebMessageReceiver>();

        receiver.MessageHandler = ReceiveMessageAsync;

        // The invocation generator needs an explicit type for the XAML-generated control.
        HybridWebView webView = hybridWebView;

        webView.SetInvokeJavaScriptTarget<IWebMessageReceiver>(receiver, WebJsonContext.Default);
    }

    
    public Task ReceiveMessageAsync(string message)
    {
        return Dispatcher.DispatchAsync(() => webMessageLabel.Text = message);
    }

    [RelayCommand]
    private async Task PerformActionAsync()
    {
        await diagnosticBridge.InvokeJavaScriptTrackedAsync("showNativeMessage", [SurveyName], [WebJsonContext.Default.String], hybridWebView);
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
            "performHeaderAction",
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

        } catch (Exception ex)
        {
            await DisplayAlertAsync("Expected test failure", ex.Message, "OK");
        }

    }

    [RelayCommand]
    private async Task TestSlowCallAsync()
    {
        try
        {
            await diagnosticBridge.InvokeJavaScriptTrackedAsync("TestJSLongFunction", [], [], hybridWebView);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Slow-call test failed", ex.Message, "OK");
        }
    }
}
