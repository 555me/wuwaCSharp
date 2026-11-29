namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerLookTowardsT
{
	public TCharacterLookAtDataUnion Target { get; set; }

	public IPlayerLookTowardsT()
	{
		Target = null;
	}
}
