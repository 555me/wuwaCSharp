using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IDiscardForEnergyToDeployTypeT
{
	public EGoalActType Type { get; set; }

	public TVarRefUnion ReserveHandCard { get; set; }

	public TVarRefUnion BoardPos { get; set; }

	public IDiscardForEnergyToDeployTypeT()
	{
		Type = EGoalActType.Deploy;
		ReserveHandCard = null;
		BoardPos = null;
	}
}
