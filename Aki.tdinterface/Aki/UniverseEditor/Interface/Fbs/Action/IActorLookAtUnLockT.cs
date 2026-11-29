namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtUnLockT
{
	public EActorLookAtMode Type { get; set; }

	public IActorLookAtUnLockT()
	{
		Type = EActorLookAtMode.Talker;
	}
}
