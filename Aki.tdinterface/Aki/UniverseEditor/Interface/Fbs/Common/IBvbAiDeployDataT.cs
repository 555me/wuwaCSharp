using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiDeployDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public TVarRefUnion BoardPos { get; set; }

	public IBvbAiDeployDataT()
	{
		Type = EBvbEventName.AIEvolution;
		HandCard = null;
		BoardPos = null;
	}
}
