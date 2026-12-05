namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandInHandInitiatorT
{
	public THandInHandInitiatorUnion Initiator { get; set; }

	public EHandType HandType { get; set; }

	public IHandInHandInitiatorT()
	{
		Initiator = null;
		HandType = EHandType.Left;
	}
}
