
using CommunityToolkit.Mvvm.Input;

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
            "showMessage",
            [SurveyName],
            [WebJsonContext.Default.String]);
    }
}
