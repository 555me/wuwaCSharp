using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class GameplayEntityExecutionContext : IGameplayEntityExecutionContext
{
	public required WuWaGoGameModeBase GameMode { get; init; }

	public required HashSet<int> ExecutingPullRodGroups { get; init; }

	public required HashSet<int> PendingBowTrapPbDataIds { get; init; }

	public required HashSet<int> PendingMovableFloorPbDataIds { get; init; }
}
