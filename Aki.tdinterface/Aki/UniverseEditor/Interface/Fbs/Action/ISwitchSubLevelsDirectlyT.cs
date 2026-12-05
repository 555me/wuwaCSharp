using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchSubLevelsDirectlyT
{
	public ESwitchSubLevelsType Type { get; set; }

	public List<string> LoadLevels { get; set; }

	public List<string> UnloadLevels { get; set; }

	public int TeleportEntityId { get; set; }

	public bool IsWaitForSwitchComplete { get; set; }

	public byte NullMask { get; set; }

	public ISwitchSubLevelsDirectlyT()
	{
		Type = ESwitchSubLevelsType.Directly;
		LoadLevels = null;
		UnloadLevels = null;
		TeleportEntityId = 0;
		IsWaitForSwitchComplete = false;
		NullMask = 0;
	}
}
