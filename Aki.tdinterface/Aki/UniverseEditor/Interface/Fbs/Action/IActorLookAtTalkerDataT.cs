namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtTalkerDataT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtTalkerDataT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		NullMask = 0;
	}
}
