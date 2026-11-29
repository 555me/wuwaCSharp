namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTargetSunSpiritCollectedT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public int SunSpiritEntityId { get; set; }

	public bool IsCollected { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckTargetSunSpiritCollectedT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		SunSpiritEntityId = 0;
		IsCollected = false;
		OnlinePlayerConditionTargetOption = null;
	}
}
