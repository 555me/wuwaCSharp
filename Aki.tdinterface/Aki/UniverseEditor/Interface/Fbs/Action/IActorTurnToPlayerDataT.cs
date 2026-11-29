namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToPlayerDataT
{
	public EActorTurnToMode Type { get; set; }

	public IActorTurnToPlayerDataT()
	{
		Type = EActorTurnToMode.Talker;
	}
}
