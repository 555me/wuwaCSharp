using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClearPlayBubbleT
{
	public List<int> EntityIds { get; set; }

	public bool OnlyClearRedDot { get; set; }

	public byte NullMask { get; set; }

	public IClearPlayBubbleT()
	{
		EntityIds = null;
		OnlyClearRedDot = false;
		NullMask = 0;
	}
}
