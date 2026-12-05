using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue
{
	public EModifyActorMaterialParamBySplineProgressType Type;

	public IModifyActorMaterialParamBySplineProgressTarget? MoveTarget;

	public int SplineEntityId;

	public List<IActorRefWithMaterialParam> ActorRefs;
}
