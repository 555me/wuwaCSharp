using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class INotifyMonsterPlayStandbyTags_SetValue
{
	public ESetBattleStateType Type;

	public List<IMonsterStandByConfig>? StandbyConfigs;
}
