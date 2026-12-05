namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveConfigT
{
	public EPerformerAiMoveToType Type { get; set; }

	public IPerformerAiMoveConfigT()
	{
		Type = EPerformerAiMoveToType.Position;
	}
}
