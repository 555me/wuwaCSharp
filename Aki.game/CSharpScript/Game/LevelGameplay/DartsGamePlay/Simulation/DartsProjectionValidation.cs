using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsProjectionValidation
{
	public required bool IsValid { get; init; }

	public required float MaxErrorPx { get; init; }

	public required List<DartsProjectionSample> Samples { get; init; }
}
