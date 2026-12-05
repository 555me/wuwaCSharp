using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowFinitely_SetValue
{
	public ENpcStandbyShowMode Type;

	public List<INpcLookAtConfig>? LookAtConfigs;

	public ENpcStandbyShowFinitelyPlayMode PlayMode;

	public List<INpcStandbyShowFinitelyInfo> Montages;
}
