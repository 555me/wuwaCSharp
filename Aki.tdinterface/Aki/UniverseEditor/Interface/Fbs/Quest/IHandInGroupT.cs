using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHandInGroupT
{
	public EHandInItemType HandInType { get; set; }

	public List<int> ItemIds { get; set; }

	public int Count { get; set; }

	public int Slot { get; set; }

	public IHandInItemRangeT ChoiceRange { get; set; }

	public IHandInGroupT()
	{
		HandInType = EHandInItemType.ItemIds;
		ItemIds = null;
		Count = 0;
		Slot = 0;
		ChoiceRange = null;
	}
}
