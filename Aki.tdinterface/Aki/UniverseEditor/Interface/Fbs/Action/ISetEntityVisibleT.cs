using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetEntityVisibleT
{
	public List<int> EntityIds { get; set; }

	public bool Visible { get; set; }

	public bool PerformDestroy { get; set; }

	public byte NullMask { get; set; }

	public ISetEntityVisibleT()
	{
		EntityIds = null;
		Visible = false;
		PerformDestroy = false;
		NullMask = 0;
	}
}
