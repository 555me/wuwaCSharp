using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class BeginFlowTemplate_SetValue
{
	public bool? _Folded;

	public List<IFlowActorUnit> Actors;

	public List<int>? MontageIds;

	public bool? UseFreeCamera;

	public IFaceShadowRangeLock? FaceShadowRangeLock;

	public bool? IsSwitchMainRole;

	public bool? IsUseSeqFace;
}
