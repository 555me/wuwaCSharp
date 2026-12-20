using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsPrepareOpenContext
{
	public required int InteractEntityId { get; init; }

	public required int MachineEntityId { get; init; }

	public required EDartsPrepareLayoutMode LayoutMode { get; init; }

	public required List<int> CompetitorIds { get; init; }

	public int? ChampionId { get; init; }
}
