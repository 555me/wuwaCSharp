using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class INotifyMonsterPerception_SetValue
{
	public ESetBattleStateType Type;

	public List<int> EntityIds;

	public IBattleStatePerceptionBehaviorType PerceptionBehaviorOption;
}
