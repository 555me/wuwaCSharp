namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleStatePerceptionBehaviorTypeT
{
	public EBattleStatePerceptionBehavior Type { get; set; }

	public IBattleStatePerceptionBehaviorTypeT()
	{
		Type = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
	}
}
