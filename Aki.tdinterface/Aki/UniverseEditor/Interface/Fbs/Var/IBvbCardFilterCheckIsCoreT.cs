namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCheckIsCoreT
{
	public EBvbCardFilterType Type { get; set; }

	public bool IsCore { get; set; }

	public IBvbCardFilterCheckIsCoreT()
	{
		Type = EBvbCardFilterType.CompareCost;
		IsCore = false;
	}
}
