namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToEmptyDataT
{
	public EActorTurnToMode Type { get; set; }

	public IActorTurnToEmptyDataT()
	{
		Type = EActorTurnToMode.Talker;
	}
}
