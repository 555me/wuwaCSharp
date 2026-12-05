namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCompareCardTypeT
{
	public EBvbCardFilterType Type { get; set; }

	public int CardType { get; set; }

	public IBvbCardFilterCompareCardTypeT()
	{
		Type = EBvbCardFilterType.CompareCost;
		CardType = 0;
	}
}
