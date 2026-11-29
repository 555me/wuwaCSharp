using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetMonsterMoveWithSpline_SetValue
{
	public EExecBattleActionType Type;

	public List<IMonsterMoveSplineConfig> MoveSplineConfigs;
}
