namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressConfigT
{
	public EModifyActorMaterialParamBySplineProgressType Type { get; set; }

	public TModifyActorMaterialParamBySplineProgressTargetUnion MoveTarget { get; set; }

	public int SplineEntityId { get; set; }

	public IModifyActorMaterialParamBySplineProgressConfigT()
	{
		Type = EModifyActorMaterialParamBySplineProgressType.EnterSpline;
		MoveTarget = null;
		SplineEntityId = 0;
	}
}
