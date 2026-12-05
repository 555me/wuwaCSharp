namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerHandInHandInitiatorT
{
	public EHandInHandInitiatorType Type { get; set; }

	public IPlayerHandInHandInitiatorT()
	{
		Type = EHandInHandInitiatorType.Player;
	}
}
