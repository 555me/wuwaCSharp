namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerceptionNotifyGatherToPlayerT
{
	public EBattleStatePerceptionBehavior Type { get; set; }

	public IPerceptionNotifyGatherToPlayerT()
	{
		Type = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
	}
}
