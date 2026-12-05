namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtEmptyDataT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtEmptyDataT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		NullMask = 0;
	}
}
