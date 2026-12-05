using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISwitchSubLevelsDirectly_SetValue
{
	public ESwitchSubLevelsType Type;

	public List<string> LoadLevels;

	public List<string> UnloadLevels;

	public int? TeleportEntityId;

	public bool? IsWaitForSwitchComplete;
}
