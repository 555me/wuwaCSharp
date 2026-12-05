using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAt_SetValue
{
	public EOverrideLookAtType Type;

	public List<ICheckFlowLookAtConfig> CheckFlowLookAtConfigs;
}
