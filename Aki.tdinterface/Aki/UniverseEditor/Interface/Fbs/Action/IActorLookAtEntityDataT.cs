namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtEntityDataT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public int EntityId { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtEntityDataT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		EntityId = 0;
		NullMask = 0;
	}
}
