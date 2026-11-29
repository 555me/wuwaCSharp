namespace CSharpScript.Game.Guide.StepInfo;

public class GuideStepInfoConstants
{
	[StaticVariableRuleIgnore]
	public static string[] StateDesc = new string[6] { "Init", "Executing", "Pending", "Break", "Finish", "End" };

	public const int GUARANTEED_TIME = 30000;

	public const int OFFSET_TIME = 2000;
}
