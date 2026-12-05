using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleTagsT
{
	public EExecBattleActionType Type { get; set; }

	public List<ISetBattleTagConfigT> Configs { get; set; }

	public ISetBattleTagsT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		Configs = null;
	}
}
