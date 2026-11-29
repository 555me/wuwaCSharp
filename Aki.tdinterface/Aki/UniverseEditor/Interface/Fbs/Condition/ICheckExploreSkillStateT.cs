namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckExploreSkillStateT
{
	public ECondition Type { get; set; }

	public ICheckPlayerAirBubbleEnabledT Condition { get; set; }

	public ICheckExploreSkillStateT()
	{
		Type = ECondition.CompareVar;
		Condition = null;
	}
}
