using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CombatMessage;

public interface IMoveSync
{
	Entity Entity { get; }

	List<MoveReplaySample> PendingMoveInfos { get; }

	MovingEntityData? CollectPendingMoveInfos();
}
