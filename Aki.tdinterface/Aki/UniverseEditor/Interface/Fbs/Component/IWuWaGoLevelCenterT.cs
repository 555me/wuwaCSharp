using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoLevelCenterT
{
	public EWuWaGoEntityType Type { get; set; }

	public string LevelKey { get; set; }

	public List<int> LevelEntityIds { get; set; }

	public IWuWaGoLevelCenterT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LevelKey = null;
		LevelEntityIds = null;
	}
}
