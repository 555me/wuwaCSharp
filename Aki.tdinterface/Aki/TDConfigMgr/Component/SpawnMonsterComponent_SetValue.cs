using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class SpawnMonsterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public ISpawnMonsterStartCondition ActiveType;

	public List<ISpawnMonsterConfig> SpawnMonsterConfigs;

	public bool? IssharedHatred;

	public ISpawnMonsterConstraintAnnularSector? SpawnMonsterConstraintType;
}
