using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseSystemConfig_SetValue
{
	public EEnableSystemType Type;

	public int TrapDefenseId;

	public List<ITrapDefenseSystemVar> Vars;
}
