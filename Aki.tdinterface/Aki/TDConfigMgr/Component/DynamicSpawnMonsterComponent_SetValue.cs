using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class DynamicSpawnMonsterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IConditionSpawnMonster> Group;
}
