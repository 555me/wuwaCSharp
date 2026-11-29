using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IDisableEntitiesT
{
	public bool IsDisabled { get; set; }

	public List<int> EntityIds { get; set; }

	public IDisableEntitiesT()
	{
		IsDisabled = false;
		EntityIds = null;
	}
}
