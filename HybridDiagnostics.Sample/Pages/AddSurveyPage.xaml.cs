namespace HybridDiagnostics.Sample;

public partial class AddSurveyPage : ContentPage
{
	public AddSurveyPage(AddSurveyViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}