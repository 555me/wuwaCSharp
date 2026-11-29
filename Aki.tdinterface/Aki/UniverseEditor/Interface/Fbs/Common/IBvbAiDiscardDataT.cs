using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiDiscardDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion ReserveHandCard { get; set; }

	public EDiscardStrategy Strategy { get; set; }

	public IBvbAiDiscardDataT()
	{
		Type = EBvbEventName.AIEvolution;
		ReserveHandCard = null;
		Strategy = EDiscardStrategy.LowestScore;
	}
}
