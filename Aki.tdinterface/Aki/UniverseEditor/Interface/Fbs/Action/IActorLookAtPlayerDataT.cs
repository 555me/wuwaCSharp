namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtPlayerDataT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtPlayerDataT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		NullMask = 0;
	}
}
