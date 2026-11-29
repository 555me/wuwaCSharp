using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INotifyMonsterPerceptionT
{
	public ESetBattleStateType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public TBattleStatePerceptionBehaviorUnion PerceptionBehaviorOption { get; set; }

	public INotifyMonsterPerceptionT()
	{
		Type = ESetBattleStateType.SetBattleTag;
		EntityIds = null;
		PerceptionBehaviorOption = null;
	}
}
