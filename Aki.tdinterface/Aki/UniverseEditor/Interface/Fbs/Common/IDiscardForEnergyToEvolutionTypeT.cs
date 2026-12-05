using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IDiscardForEnergyToEvolutionTypeT
{
	public EGoalActType Type { get; set; }

	public TVarRefUnion ReserveBoardCard { get; set; }

	public TVarRefUnion ReserveHandCard { get; set; }

	public IDiscardForEnergyToEvolutionTypeT()
	{
		Type = EGoalActType.Deploy;
		ReserveBoardCard = null;
		ReserveHandCard = null;
	}
}
