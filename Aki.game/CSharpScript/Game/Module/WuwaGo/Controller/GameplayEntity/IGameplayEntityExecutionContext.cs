using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public interface IGameplayEntityExecutionContext
{
	WuWaGoGameModeBase GameMode { get; }

	HashSet<int> ExecutingPullRodGroups { get; }

	HashSet<int> PendingBowTrapPbDataIds { get; }

	HashSet<int> PendingMovableFloorPbDataIds { get; }
}
