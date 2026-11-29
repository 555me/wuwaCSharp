namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveToEntityT
{
	public EPerformerAiMoveToType Type { get; set; }

	public int EntityId { get; set; }

	public IPerformerAiMoveToEntityT()
	{
		Type = EPerformerAiMoveToType.Position;
		EntityId = 0;
	}
}
