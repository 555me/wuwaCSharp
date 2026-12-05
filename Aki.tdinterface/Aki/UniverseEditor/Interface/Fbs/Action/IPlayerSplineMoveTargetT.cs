namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerSplineMoveTargetT
{
	public ESplineMoveTargetType Type { get; set; }

	public IThreeStageSplineMoveMontageT CustomMoveMontage { get; set; }

	public IPlayerSplineMoveTargetT()
	{
		Type = ESplineMoveTargetType.Entity;
		CustomMoveMontage = null;
	}
}
