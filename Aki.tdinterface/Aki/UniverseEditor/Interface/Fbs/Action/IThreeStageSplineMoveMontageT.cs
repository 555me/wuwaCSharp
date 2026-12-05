namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IThreeStageSplineMoveMontageT
{
	public ESplineMoveMontageType Type { get; set; }

	public string MontagePath { get; set; }

	public IThreeStageSplineMoveMontageT()
	{
		Type = ESplineMoveMontageType.ThreeStageMontage;
		MontagePath = null;
	}
}
