using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHandInItemT
{
	public EHandInItemType HandInType { get; set; }

	public List<int> ItemIds { get; set; }

	public int Count { get; set; }

	public IHandInItemT()
	{
		HandInType = EHandInItemType.ItemIds;
		ItemIds = null;
		Count = 0;
	}
}
