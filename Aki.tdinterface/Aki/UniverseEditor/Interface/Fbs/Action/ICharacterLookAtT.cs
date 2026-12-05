namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtT
{
	public int CharEntityId { get; set; }

	public TCharacterLookAtDataUnion Target { get; set; }

	public ICharacterLookAtT()
	{
		CharEntityId = 0;
		Target = null;
	}
}
