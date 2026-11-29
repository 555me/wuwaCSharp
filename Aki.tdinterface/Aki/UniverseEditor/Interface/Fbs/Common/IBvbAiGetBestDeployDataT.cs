using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiGetBestDeployDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public TVarRefUnion BoardPosStored { get; set; }

	public IBvbAiGetBestDeployDataT()
	{
		Type = EBvbEventName.AIEvolution;
		HandCard = null;
		BoardPosStored = null;
	}
}
