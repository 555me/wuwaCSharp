using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TCsvTrapDefenseMonsterGroupDataT
{
	public int Id { get; set; }

	public List<ITrapDefenseMonsterGroupT> Monsters { get; set; }

	public TCsvTrapDefenseMonsterGroupDataT()
	{
		Id = 0;
		Monsters = null;
	}
}
