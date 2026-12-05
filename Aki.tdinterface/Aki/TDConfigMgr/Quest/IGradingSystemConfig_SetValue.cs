using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IGradingSystemConfig_SetValue
{
	public EEnableSystemType Type;

	public int GradingSystemId;

	public List<IGradingSystemVar>? Vars;
}
