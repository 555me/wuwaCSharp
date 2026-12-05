using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TCsvTrapDefenseWaveDataT
{
	public int Id { get; set; }

	public List<ITrapDefenseSpawnMonsterT> SpawnMonsters { get; set; }

	public TCsvTrapDefenseWaveDataT()
	{
		Id = 0;
		SpawnMonsters = null;
	}
}
