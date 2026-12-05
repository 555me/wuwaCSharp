using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetEntityClientVisibleSaveT
{
	public List<int> EntityIds { get; set; }

	public bool Visible { get; set; }

	public ISetEntityClientVisibleSaveT()
	{
		EntityIds = null;
		Visible = false;
	}
}
