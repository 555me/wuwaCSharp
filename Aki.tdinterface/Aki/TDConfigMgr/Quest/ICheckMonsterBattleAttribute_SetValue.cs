using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class ICheckMonsterBattleAttribute_SetValue
{
	public ETargetBattleAttribute Type;

	public IHealthAttributeToTarget Option;

	public List<int> EntityIds;
}
