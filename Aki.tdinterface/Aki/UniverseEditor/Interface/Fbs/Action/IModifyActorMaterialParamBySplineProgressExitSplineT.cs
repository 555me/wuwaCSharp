namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressExitSplineT
{
	public EModifyActorMaterialParamBySplineProgressType Type { get; set; }

	public TModifyActorMaterialParamBySplineProgressTargetUnion MoveTarget { get; set; }

	public int SplineEntityId { get; set; }

	public IModifyActorMaterialParamBySplineProgressExitSplineT()
	{
		Type = EModifyActorMaterialParamBySplineProgressType.EnterSpline;
		MoveTarget = null;
		SplineEntityId = 0;
	}
}
