
using CommunityToolkit.Mvvm.Input;
using HybridDiagnostics.Sample.Web;

namespace HybridDiagnostics.Sample;

public partial class MainPage : ContentPage, IWebMessageReceiver
{
    //[ObservableProperty]
    public string SurveyName { get; set; } = "";

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;

        // The invocation generator needs an explicit type for the XAML-generated control.
        HybridWebView webView = hybridWebView;
        webView.SetInvokeJavaScriptTarget<IWebMessageReceiver>(this, WebJsonContext.Default);
    }

    public Task ReceiveMessageAsync(string message)
    {
        return Dispatcher.DispatchAsync(() => webMessageLabel.Text = message);
    }

    [RelayCommand]
    private async Task PerformActionAsync()
    {
        await hybridWebView.InvokeJavaScriptAsync(
            "showNativeMessage",
            [SurveyName],
            [WebJsonContext.Default.String]);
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
        await hybridWebView.InvokeJavaScriptAsync(
            "performHeaderAction",
            [action],
            [WebJsonContext.Default.String]);
    }

    [RelayCommand]
    private async Task FocusWeb()
    {
        if (!hybridWebView.Focus())
        {
            throw new InvalidOperationException("The WebView could not receive native focus.");
        }

        await hybridWebView.InvokeJavaScriptAsync("focusSurveyNote", [], []);
    }
}
