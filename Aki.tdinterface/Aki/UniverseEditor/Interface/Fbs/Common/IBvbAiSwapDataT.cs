using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiSwapDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion BoardCard1 { get; set; }

	public TVarRefUnion BoardCard2 { get; set; }

	public IBvbAiSwapDataT()
	{
		Type = EBvbEventName.AIEvolution;
		BoardCard1 = null;
		BoardCard2 = null;
	}
}
