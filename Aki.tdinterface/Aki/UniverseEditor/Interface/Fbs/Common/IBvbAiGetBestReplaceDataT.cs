using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiGetBestReplaceDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public TVarRefUnion BoardCardStored { get; set; }

	public IBvbAiGetBestReplaceDataT()
	{
		Type = EBvbEventName.AIEvolution;
		HandCard = null;
		BoardCardStored = null;
	}
}
