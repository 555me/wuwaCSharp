namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCollectedSunSpiritCountT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public int AreaId { get; set; }

	public ECompare Compare { get; set; }

	public int Count { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckCollectedSunSpiritCountT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		AreaId = 0;
		Compare = ECompare.Eq;
		Count = 0;
		OnlinePlayerConditionTargetOption = null;
	}
}
