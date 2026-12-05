using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventMonsterInfo : ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	ETowerDefenseEventMonsterDeathType DeathType { get; set; }

	int BuffRadius { get; set; }

	List<int>? BuffIds { get; set; }

	List<int>? SpawnIds { get; set; }

	int PolluteRadius { get; set; }
}
