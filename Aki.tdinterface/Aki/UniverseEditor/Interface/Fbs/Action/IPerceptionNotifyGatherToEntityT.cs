namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerceptionNotifyGatherToEntityT
{
	public EBattleStatePerceptionBehavior Type { get; set; }

	public int EntityId { get; set; }

	public IPerceptionNotifyGatherToEntityT()
	{
		Type = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
		EntityId = 0;
	}
}
