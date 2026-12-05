namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCheckHasOptimalFactorT
{
	public EBvbCardFilterType Type { get; set; }

	public TVarRefUnion HandCard { get; set; }

	public IBvbCardFilterCheckHasOptimalFactorT()
	{
		Type = EBvbCardFilterType.CompareCost;
		HandCard = null;
	}
}
