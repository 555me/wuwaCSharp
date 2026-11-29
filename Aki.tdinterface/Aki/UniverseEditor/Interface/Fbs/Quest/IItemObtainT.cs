using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IItemObtainT
{
	public EShowUiType Type { get; set; }

	public List<int> ItemIds { get; set; }

	public byte NullMask { get; set; }

	public IItemObtainT()
	{
		Type = EShowUiType.All;
		ItemIds = null;
		NullMask = 0;
	}
}
