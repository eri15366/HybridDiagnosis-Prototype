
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
}
