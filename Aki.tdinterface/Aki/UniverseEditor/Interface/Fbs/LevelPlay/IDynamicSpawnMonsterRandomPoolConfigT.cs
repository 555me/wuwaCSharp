using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDynamicSpawnMonsterRandomPoolConfigT
{
	public int Id { get; set; }

	public EMonsterSourceType MonsterSource { get; set; }

	public List<IDynamicSpawnMonsterGroupT> MonsterGroup { get; set; }

	public IDynamicSpawnMonsterRandomPoolConfigT()
	{
		Id = 0;
		MonsterSource = EMonsterSourceType.EntityTemplate;
		MonsterGroup = null;
	}
}
