using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressEnterSplineT
{
	public EModifyActorMaterialParamBySplineProgressType Type { get; set; }

	public TModifyActorMaterialParamBySplineProgressTargetUnion MoveTarget { get; set; }

	public int SplineEntityId { get; set; }

	public List<IActorRefWithMaterialParamT> ActorRefs { get; set; }

	public IModifyActorMaterialParamBySplineProgressEnterSplineT()
	{
		Type = EModifyActorMaterialParamBySplineProgressType.EnterSpline;
		MoveTarget = null;
		SplineEntityId = 0;
		ActorRefs = null;
	}
}
