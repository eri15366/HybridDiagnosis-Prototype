namespace HybridDiagnostics.Sample.Web;

public class SurveyFormDefinition 
{
	public int Id { get; init; }
	public string Name { get; init; } = "";
	public string Description { get; init; } = "";
	public List<SurveyQuestionDefinition> Questions { get; init; } = [];
	//public SurveyFormDefinition()
	//{
	
	//}
}