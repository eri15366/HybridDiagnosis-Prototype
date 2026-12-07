using HybridDiagnostics.Sample.Models;
using SQLite;

namespace HybridDiagnostics.Sample.Data;

public class SurveyDatabase
{
    private SQLiteAsyncConnection? database;

    private async Task Init()
    {
        if (database is not null)
            return;

        string databasePath =
            Path.Combine(FileSystem.AppDataDirectory, "surveys.db3");

        database = new SQLiteAsyncConnection(databasePath);

        await database.CreateTableAsync<Survey>();
        await database.CreateTableAsync<Question>();
    }

    public async Task SaveSurveyAsync(
        Survey survey,
        IEnumerable<Question> questions) // Interface as enumerable to iterate over
    {
        await Init();

        await database!.InsertAsync(survey);

        foreach (Question question in questions)
        {
            question.SurveyId = survey.Id;

            await database.InsertAsync(question);
        }
    }

    public async Task<List<Survey>> GetSurveysAsync()
    {
        await Init();

        return await database!.Table<Survey>().ToListAsync();
    }

    public async Task<List<Question>> GetSurveyQuestionsAsync(int surveyId)
    {
        await Init();

        return await database!.Table<Question>().Where(question => question.SurveyId == surveyId).OrderBy(question => question.Id).ToListAsync();
    }
}