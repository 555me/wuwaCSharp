using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class MonsterGachaBaseComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<int> MonsterEntityIds;

	public List<IMonsterGachaSlot> Config;

	public List<IMonsterFormation> Formation;
}
