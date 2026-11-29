using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetMonsterMoveTarget_SetValue
{
	public EExecBattleActionType Type;

	public int TargetEntityId;

	public EMoveEvent? MoveEvent;

	public List<int> MonsterEntityIds;
}
