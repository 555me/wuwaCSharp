using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitMonsterMoveWithSplineT
{
	public EExecBattleActionType Type { get; set; }

	public List<int> TargetEntities { get; set; }

	public IExitMonsterMoveWithSplineT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		TargetEntities = null;
	}
}
