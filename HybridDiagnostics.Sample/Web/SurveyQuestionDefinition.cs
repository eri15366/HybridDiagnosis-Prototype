using HybridDiagnostics.Sample.Models;

namespace HybridDiagnostics.Sample.Web;

public class SurveyQuestionDefinition
{
	public int Id { get; init; }
	public string Name { get; init; } = "";
	public string Description { get; init; } = "";
	public QuestionType Type { get; init; }

	//public SurveyQuestionDefinition()
	//{
		
	//}
}