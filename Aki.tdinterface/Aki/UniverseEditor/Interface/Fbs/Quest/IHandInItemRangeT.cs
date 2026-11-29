using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHandInItemRangeT
{
	public EHandInItemType HandInType { get; set; }

	public List<int> ItemIds { get; set; }

	public IHandInItemRangeT()
	{
		HandInType = EHandInItemType.ItemIds;
		ItemIds = null;
	}
}
