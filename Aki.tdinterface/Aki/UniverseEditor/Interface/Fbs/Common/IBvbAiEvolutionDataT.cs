using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiEvolutionDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public TVarRefUnion BoardCard { get; set; }

	public IBvbAiEvolutionDataT()
	{
		Type = EBvbEventName.AIEvolution;
		HandCard = null;
		BoardCard = null;
	}
}
