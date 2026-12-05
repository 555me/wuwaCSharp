using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoGearT
{
	public EWuWaGoEntityType Type { get; set; }

	public List<int> GridEntityIds { get; set; }

	public IWuWaGoGearT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		GridEntityIds = null;
	}
}
