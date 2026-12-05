using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBindCrossSceneSyncKillMonsterT
{
	public List<int> EntityBundleIds { get; set; }

	public IBindCrossSceneSyncKillMonsterT()
	{
		EntityBundleIds = null;
	}
}
