namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtOtherActorT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public int ActorIndex { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtOtherActorT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		ActorIndex = 0;
		NullMask = 0;
	}
}
