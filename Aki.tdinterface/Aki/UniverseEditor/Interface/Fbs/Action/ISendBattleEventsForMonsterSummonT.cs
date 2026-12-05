using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendBattleEventsForMonsterSummonT
{
	public EExecBattleActionType Type { get; set; }

	public List<ISendBattleEventsForMonsterSummonConfigT> Configs { get; set; }

	public ISendBattleEventsForMonsterSummonT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		Configs = null;
	}
}
