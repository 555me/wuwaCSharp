namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleStateTypeT
{
	public EDetectBattleConditionType Type { get; set; }

	public IDetectBattleStateTypeT()
	{
		Type = EDetectBattleConditionType.DetectBattleTag;
	}
}
