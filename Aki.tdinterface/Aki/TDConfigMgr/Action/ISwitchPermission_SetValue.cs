using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISwitchPermission_SetValue
{
	public ESwitchSubLevelsType Type;

	public bool IsAllowClientSwitch;

	public List<string> Levels;
}
