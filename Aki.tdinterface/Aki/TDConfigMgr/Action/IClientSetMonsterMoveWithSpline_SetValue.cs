using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IClientSetMonsterMoveWithSpline_SetValue
{
	public EExecClientBattleActionType Type;

	public List<IMonsterMoveSplineConfig> MoveSplineConfigs;
}
