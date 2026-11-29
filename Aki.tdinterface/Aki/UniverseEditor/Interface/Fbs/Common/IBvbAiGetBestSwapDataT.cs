using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiGetBestSwapDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion BoardCard1Stored { get; set; }

	public TVarRefUnion BoardCard2Stored { get; set; }

	public IBvbAiGetBestSwapDataT()
	{
		Type = EBvbEventName.AIEvolution;
		BoardCard1Stored = null;
		BoardCard2Stored = null;
	}
}
