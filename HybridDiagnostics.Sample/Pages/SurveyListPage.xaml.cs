using CommunityToolkit.Mvvm.Input;
using HybridDiagnostics.Sample.Data;
using HybridDiagnostics.Sample.Models;
using HybridDiagnostics.Sample.Pages;
using System.Collections.ObjectModel;

namespace HybridDiagnostics.Sample;

public partial class SurveyListPage : ContentPage
{
    public string Message { get; set; } = "default";

    public ObservableCollection<Survey> Surveys { get; } = [];

    private readonly SurveyDatabase database;

    public SurveyListPage()
    {
        InitializeComponent();

        this.database = AppServices.GetRequiredService<SurveyDatabase>(); ;

        BindingContext = this;
    }

    public async void AddSurveyOnClick(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddSurveyPage));


    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var surveys = await database.GetSurveysAsync();

        Surveys.Clear();

        foreach (var survey in surveys)
        {
            Surveys.Add(survey);
        }
    }

    [RelayCommand]
    private async Task OpenSurveyAsync(int surveyId)
    {
        //var questions = await database.GetSurveyQuestionsAsync(surveyId);

        await Shell.Current.GoToAsync(nameof(SurveyPage), new ShellNavigationQueryParameters
        {
            ["SurveyId"] = surveyId
        });
    }
}