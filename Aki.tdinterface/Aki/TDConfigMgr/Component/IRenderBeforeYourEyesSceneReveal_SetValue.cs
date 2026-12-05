using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IRenderBeforeYourEyesSceneReveal_SetValue
{
	public ERenderSpecifiedRangeType Type;

	public ITargetEntityType CenterTarget;

	public List<IRenderStateRadiusConfig> StateRadiusConfigs;
}
