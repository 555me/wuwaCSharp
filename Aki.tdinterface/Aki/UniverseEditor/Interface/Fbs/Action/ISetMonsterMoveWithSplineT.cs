using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMonsterMoveWithSplineT
{
	public EExecBattleActionType Type { get; set; }

	public List<IMonsterMoveSplineConfigT> MoveSplineConfigs { get; set; }

	public ISetMonsterMoveWithSplineT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		MoveSplineConfigs = null;
	}
}
