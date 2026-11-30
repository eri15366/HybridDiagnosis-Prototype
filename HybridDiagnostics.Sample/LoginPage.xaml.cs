namespace HybridDiagnostics.Sample;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

	private async void OpenWebView()
	{
		await Shell.Current.GoToAsync(nameof(MainPage));
	}

	private async void AttemptLoginOnClick(object sender, EventArgs e)
	{
		if (ValidateLogin()) { 
            OpenWebView();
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