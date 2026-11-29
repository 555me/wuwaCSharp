using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiChangeDataT
{
	public EBvbEventName Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public IBvbAiChangeDataT()
	{
		Type = EBvbEventName.AIEvolution;
		HandCard = null;
	}
}
