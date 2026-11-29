namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveMontageTypeT
{
	public ESplineMoveMontageType Type { get; set; }

	public ISplineMoveMontageTypeT()
	{
		Type = ESplineMoveMontageType.ThreeStageMontage;
	}
}
