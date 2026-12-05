using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadSubLevelsT
{
	public ESwitchSubLevelsType Type { get; set; }

	public List<string> PreloadLevels { get; set; }

	public IPreloadSubLevelsT()
	{
		Type = ESwitchSubLevelsType.Directly;
		PreloadLevels = null;
	}
}
