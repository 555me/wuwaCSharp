using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryGetItemT
{
	public int ActivityId { get; set; }

	public List<int> ItemId { get; set; }

	public IHonamiStoryGetItemT()
	{
		ActivityId = 0;
		ItemId = null;
	}
}
