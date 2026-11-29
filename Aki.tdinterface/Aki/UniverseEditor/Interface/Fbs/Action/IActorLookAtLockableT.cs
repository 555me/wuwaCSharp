namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtLockableT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtLockableT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		NullMask = 0;
	}
}
