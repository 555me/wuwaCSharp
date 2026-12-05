using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDynamicSpawnMonsterRandomPoolConfigsT
{
	public List<IDynamicSpawnMonsterRandomPoolConfigT> Pools { get; set; }

	public IDynamicSpawnMonsterRandomPoolConfigsT()
	{
		Pools = null;
	}
}
