using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISendBattleEventsForMonsterSummon_SetValue
{
	public EExecBattleActionType Type;

	public List<ISendBattleEventsForMonsterSummonConfig> Configs;
}
