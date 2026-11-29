using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchPermissionT
{
	public ESwitchSubLevelsType Type { get; set; }

	public bool IsAllowClientSwitch { get; set; }

	public List<string> Levels { get; set; }

	public ISwitchPermissionT()
	{
		Type = ESwitchSubLevelsType.Directly;
		IsAllowClientSwitch = false;
		Levels = null;
	}
}
