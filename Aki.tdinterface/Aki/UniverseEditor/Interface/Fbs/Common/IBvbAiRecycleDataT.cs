using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiRecycleDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion BoardCard { get; set; }

	public IBvbAiRecycleDataT()
	{
		Type = EBvbEventName.AIEvolution;
		BoardCard = null;
	}
}
