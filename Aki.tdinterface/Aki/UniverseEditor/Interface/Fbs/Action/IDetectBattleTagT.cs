namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleTagT
{
	public EDetectBattleConditionType Type { get; set; }

	public int EntityId { get; set; }

	public IDetectBattleMonsterOnGroundT TagOption { get; set; }

	public float MaxWaitTime { get; set; }

	public IDetectBattleTagT()
	{
		Type = EDetectBattleConditionType.DetectBattleTag;
		EntityId = 0;
		TagOption = null;
		MaxWaitTime = 0f;
	}
}
