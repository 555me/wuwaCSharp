using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendBattleEventsT
{
	public EExecBattleActionType Type { get; set; }

	public List<ISetBattleTagConfigT> Configs { get; set; }

	public ISendBattleEventsT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		Configs = null;
	}
}
