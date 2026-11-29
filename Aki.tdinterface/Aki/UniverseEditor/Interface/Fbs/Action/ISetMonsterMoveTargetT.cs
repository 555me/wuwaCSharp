using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMonsterMoveTargetT
{
	public EExecBattleActionType Type { get; set; }

	public int TargetEntityId { get; set; }

	public EMoveEvent MoveEvent { get; set; }

	public List<int> MonsterEntityIds { get; set; }

	public byte NullMask { get; set; }

	public ISetMonsterMoveTargetT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		TargetEntityId = 0;
		MoveEvent = EMoveEvent.Walk;
		MonsterEntityIds = null;
		NullMask = 0;
	}
}
