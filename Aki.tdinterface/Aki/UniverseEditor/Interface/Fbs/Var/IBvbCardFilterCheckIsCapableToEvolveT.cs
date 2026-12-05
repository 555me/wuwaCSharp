namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCheckIsCapableToEvolveT
{
	public EBvbCardFilterType Type { get; set; }

	public int Cost { get; set; }

	public IBvbCardFilterCheckIsCapableToEvolveT()
	{
		Type = EBvbCardFilterType.CompareCost;
		Cost = 0;
	}
}
