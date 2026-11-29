using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitMonsterMoveTargetT
{
	public EExecBattleActionType Type { get; set; }

	public List<int> TargetEntities { get; set; }

	public IExitMonsterMoveTargetT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		TargetEntities = null;
	}
}
