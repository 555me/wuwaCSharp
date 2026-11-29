namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IExploreSkillConditionT
{
	public EExploreSkillConditionType Type { get; set; }

	public IExploreSkillConditionT()
	{
		Type = EExploreSkillConditionType.PlayerAirBubbleEnabled;
	}
}
