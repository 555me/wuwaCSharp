using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveToPositionT
{
	public EPerformerAiMoveToType Type { get; set; }

	public IVectorInfoT Destination { get; set; }

	public IPerformerAiMoveToPositionT()
	{
		Type = EPerformerAiMoveToType.Position;
		Destination = null;
	}
}
