using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiRearrangeDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion BoardCard { get; set; }

	public TVarRefUnion BoardPos { get; set; }

	public IBvbAiRearrangeDataT()
	{
		Type = EBvbEventName.AIEvolution;
		BoardCard = null;
		BoardPos = null;
	}
}
