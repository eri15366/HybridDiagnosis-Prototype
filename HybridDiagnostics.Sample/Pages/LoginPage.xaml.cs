using HybridDiagnostics.src;

namespace HybridDiagnostics.Sample;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

	private async Task OpenWebView()
	{
		await Shell.Current.GoToAsync(nameof(SurveyListPage));
	}


	private async void OpenExperimentView(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(MainPage));
	}

	private async void AttemptLoginOnClick(object? sender, EventArgs e)
	{
		if (ValidateLogin())
		{
			await OpenWebView();
		}
	}

	//  Function used for validation - hardcoded for POC
	private Boolean ValidateLogin()
	{
		if (usernameEntry.Text == "admin" && passwordEntry.Text == "password") 
		{
			return true;
		}
		return false;
	}

	private async void TestEvent(object? sender, EventArgs e)
	{
		var service = IPlatformApplication.Current?.Services.GetRequiredService<DiagnosticService>() ?? throw new InvalidOperationException("Application services are unavailable.");

		var bridge = new DiagnosticBridge(service);

        await bridge.TrackAsync(
            ".NET",
            "TestDelay",
            () => Task.Delay(1000));

        var recordedEvents = service.Events;

        try
        {
            await bridge.TrackAsync(".NET", "TestFailure", async () =>
            {
                await Task.Delay(100);
                throw new InvalidOperationException("Deliberate test failure");
            });
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
}