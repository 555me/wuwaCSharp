namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerAirBubbleEnabledT
{
	public EExploreSkillConditionType Type { get; set; }

	public bool IsEnabled { get; set; }

	public ICheckPlayerAirBubbleEnabledT()
	{
		Type = EExploreSkillConditionType.PlayerAirBubbleEnabled;
		IsEnabled = false;
	}
}
