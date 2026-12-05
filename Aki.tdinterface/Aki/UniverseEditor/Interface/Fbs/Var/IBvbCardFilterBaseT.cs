namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterBaseT
{
	public EBvbCardFilterType Type { get; set; }

	public IBvbCardFilterBaseT()
	{
		Type = EBvbCardFilterType.CompareCost;
	}
}
