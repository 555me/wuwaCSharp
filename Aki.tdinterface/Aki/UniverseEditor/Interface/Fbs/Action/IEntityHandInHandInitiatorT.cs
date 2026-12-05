namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityHandInHandInitiatorT
{
	public EHandInHandInitiatorType Type { get; set; }

	public int EntityId { get; set; }

	public IEntityHandInHandInitiatorT()
	{
		Type = EHandInHandInitiatorType.Player;
		EntityId = 0;
	}
}
