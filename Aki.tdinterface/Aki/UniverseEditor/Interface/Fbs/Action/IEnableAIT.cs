using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAIT
{
	public List<int> EntityIds { get; set; }

	public bool IsEnable { get; set; }

	public IEnableAIT()
	{
		EntityIds = null;
		IsEnable = false;
	}
}
