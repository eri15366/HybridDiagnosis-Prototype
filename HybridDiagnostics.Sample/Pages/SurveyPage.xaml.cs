using HybridDiagnostics.Sample.Data;
using HybridDiagnostics.Sample.Web;
using HybridDiagnostics.src;
using Microsoft.Extensions.Logging;

namespace HybridDiagnostics.Sample.Pages;

public partial class SurveyPage : ContentPage, IQueryAttributable
{
	private int? surveyId;
	public SurveyPage()
	{
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.TryGetValue("SurveyId", out var value) && value is int id)
		{
			surveyId = id;
		}
	}

	private Task SendSurveyToWebAsync(SurveyFormDefinition form)
	{
		var bridge = AppServices.GetRequiredService<DiagnosticBridge>();

		return bridge.InvokeJavaScriptTrackedAsync("renderSurvey", [form], [WebJsonContext.Default.SurveyFormDefinition], hybridWebView);

	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (surveyId is not int id)
		{
			AppServices.GetRequiredService<ILogger<SurveyPage>>().LogWarning("SurveyPage opened without a survey ID.");
			return;
		}



		var database = AppServices.GetRequiredService<SurveyDatabase>();
		var survey = (await database.GetSurveysAsync()).FirstOrDefault(item => item.Id == id);

		if (survey is null)
		{
			AppServices.GetRequiredService<ILogger<SurveyPage>>().LogWarning("Survey {SurveyId} was not found.", id);
			return;
		}

		var questions = await database.GetSurveyQuestionsAsync(id);

		var form = new SurveyFormDefinition
		{
			Id = survey.Id,
			Name = survey.Name,
			Description = survey.Description,
			Questions = questions.Select(question => new SurveyQuestionDefinition
			{
				Id = question.Id,
				Name = question.Name,
				Description = question.Description,
				Type = question.Type
			}).ToList()

		};

		await SendSurveyToWebAsync(form);


    }
}