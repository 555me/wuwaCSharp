using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTags_SetValue
{
	public EExecBattleActionType Type;

	public List<ISetBattleTagConfig> Configs;
}
