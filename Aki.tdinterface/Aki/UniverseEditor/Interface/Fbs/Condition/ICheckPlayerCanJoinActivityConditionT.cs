namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerCanJoinActivityConditionT
{
	public ECondition Type { get; set; }

	public ICheckPlayerCanJoinRogueT Config { get; set; }

	public ICheckPlayerCanJoinActivityConditionT()
	{
		Type = ECondition.CompareVar;
		Config = null;
	}
}
