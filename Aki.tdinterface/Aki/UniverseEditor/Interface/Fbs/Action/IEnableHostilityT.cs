using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableHostilityT
{
	public bool IsEnable { get; set; }

	public List<int> EntityIds { get; set; }

	public IEnableHostilityT()
	{
		IsEnable = false;
		EntityIds = null;
	}
}
