namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToTalkerDataT
{
	public EActorTurnToMode Type { get; set; }

	public IActorTurnToTalkerDataT()
	{
		Type = EActorTurnToMode.Talker;
	}
}
