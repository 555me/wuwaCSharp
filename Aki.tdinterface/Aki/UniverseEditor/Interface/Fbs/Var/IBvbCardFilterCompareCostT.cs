namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCompareCostT
{
	public EBvbCardFilterType Type { get; set; }

	public EVarCompare CompareType { get; set; }

	public int Cost { get; set; }

	public IBvbCardFilterCompareCostT()
	{
		Type = EBvbCardFilterType.CompareCost;
		CompareType = EVarCompare.Eq;
		Cost = 0;
	}
}
