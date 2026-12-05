using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicLevelPlayDarkTideT
{
	public EDynamicLevelPlayType Type { get; set; }

	public List<int> SpotTags { get; set; }

	public IDynamicLevelPlayDarkTideT()
	{
		Type = EDynamicLevelPlayType.DarkTide;
		SpotTags = null;
	}
}
