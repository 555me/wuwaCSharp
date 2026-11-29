using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IServerForceEnableLevelPlayT
{
	public List<IEnableLevelPlayConfigT> Configs { get; set; }

	public IServerForceEnableLevelPlayT()
	{
		Configs = null;
	}
}
