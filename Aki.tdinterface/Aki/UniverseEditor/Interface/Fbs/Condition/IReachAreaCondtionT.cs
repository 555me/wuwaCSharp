namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IReachAreaCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public int RangeEntityId { get; set; }

	public IReachAreaCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		RangeEntityId = 0;
	}
}
