namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToEntityDataT
{
	public EActorTurnToMode Type { get; set; }

	public int EntityId { get; set; }

	public IActorTurnToEntityDataT()
	{
		Type = EActorTurnToMode.Talker;
		EntityId = 0;
	}
}
