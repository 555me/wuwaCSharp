using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowMode_SetValue
{
	public ENpcStandbyShowMode Type;

	public List<INpcLookAtConfig>? LookAtConfigs;
}
