namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToDataT
{
	public EActorTurnToMode Type { get; set; }

	public IActorTurnToDataT()
	{
		Type = EActorTurnToMode.Talker;
	}
}
