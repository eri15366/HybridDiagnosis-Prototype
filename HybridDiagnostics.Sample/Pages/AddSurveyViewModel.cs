

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using HybridDiagnostics.Sample.Models;
using HybridDiagnostics.Sample.Data;

namespace HybridDiagnostics.Sample;

public partial class AddSurveyViewModel : ObservableObject
{
    private readonly SurveyDatabase database;


    [ObservableProperty]
    public partial string SurveyName { get; set; } = "";

    [ObservableProperty]
    public partial string Description { get; set; } = "";

    [ObservableProperty]
    public partial string QuestionName { get; set; } = "";

    [ObservableProperty]
    public partial QuestionType SelectedQuestionType { get; set; } = QuestionType.Text;

	public ObservableCollection<Question> Questions { get; } = [];

	public List<QuestionType> QuestionTypes { get; } = [
			QuestionType.Text,
			QuestionType.Rating
		];

	public AddSurveyViewModel(SurveyDatabase database)
	{
        this.database = database;
	}


    [RelayCommand]
    private void  AddQuestion()
    {
        if (string.IsNullOrWhiteSpace(QuestionName)) return;

        Questions.Add(new Question
        {
            Id = Questions.Count + 1,
            Name = QuestionName,
            Type = SelectedQuestionType
        });
    }

    [RelayCommand]
    private async Task CreateSurvey()
    {
        var survey = new Survey
        {
            Name = SurveyName,
            Description = Description,
        };

        var questions = Questions;

        //var database =
        //    Application.Current!
        //        .Handler!
        //        .MauiContext!
        //        .Services
        //        .GetRequiredService<SurveyDatabase>();

        await database.SaveSurveyAsync(survey, questions);

        await Shell.Current.GoToAsync(nameof(SurveyListPage));
    }
    
}