namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtDataT
{
	public EActorLookAtMode Type { get; set; }

	public IActorLookAtDataT()
	{
		Type = EActorLookAtMode.Talker;
	}
}
