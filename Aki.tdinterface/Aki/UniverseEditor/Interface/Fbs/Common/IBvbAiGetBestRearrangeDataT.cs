using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiGetBestRearrangeDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion BoardCardStored { get; set; }

	public TVarRefUnion BoardPosStored { get; set; }

	public IBvbAiGetBestRearrangeDataT()
	{
		Type = EBvbEventName.AIEvolution;
		BoardCardStored = null;
		BoardPosStored = null;
	}
}
