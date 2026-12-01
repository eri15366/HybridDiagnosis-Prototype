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
}