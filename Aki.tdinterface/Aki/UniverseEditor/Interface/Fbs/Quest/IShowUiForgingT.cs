using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IShowUiForgingT
{
	public EShowUiType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public List<int> ProductIds { get; set; }

	public byte NullMask { get; set; }

	public IShowUiForgingT()
	{
		Type = EShowUiType.All;
		EntityIds = null;
		ProductIds = null;
		NullMask = 0;
	}
}
