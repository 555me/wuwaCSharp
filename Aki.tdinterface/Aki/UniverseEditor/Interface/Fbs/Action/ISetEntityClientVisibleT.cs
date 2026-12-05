using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetEntityClientVisibleT
{
	public List<int> EntityIds { get; set; }

	public bool Visible { get; set; }

	public ISetEntityClientVisibleT()
	{
		EntityIds = null;
		Visible = false;
	}
}
