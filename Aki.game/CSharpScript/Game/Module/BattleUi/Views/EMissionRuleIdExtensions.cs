namespace CSharpScript.Game.Module.BattleUi.Views;

public static class EMissionRuleIdExtensions
{
	public static string ToString(this EMissionRuleId ruleId)
	{
		return ruleId switch
		{
			EMissionRuleId.Default => "default", 
			EMissionRuleId.HonamiStory => "honamiStory", 
			EMissionRuleId.SpringManor => "springManor", 
			_ => ruleId.ToString(), 
		};
	}
}
