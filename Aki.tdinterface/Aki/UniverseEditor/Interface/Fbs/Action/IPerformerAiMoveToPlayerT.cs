namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveToPlayerT
{
	public EPerformerAiMoveToType Type { get; set; }

	public IPerformerAiMoveToPlayerT()
	{
		Type = EPerformerAiMoveToType.Position;
	}
}
