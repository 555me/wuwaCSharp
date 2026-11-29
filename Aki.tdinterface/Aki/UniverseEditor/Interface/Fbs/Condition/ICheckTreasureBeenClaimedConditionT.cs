namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTreasureBeenClaimedConditionT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public ICheckTreasureBeenClaimedConditionT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
	}
}
