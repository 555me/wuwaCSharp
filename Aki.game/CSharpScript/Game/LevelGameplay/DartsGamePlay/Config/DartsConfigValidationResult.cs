using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsConfigValidationResult
{
	public required bool IsValid { get; init; }

	public required List<string> Errors { get; init; }

	public required List<string> Warnings { get; init; }
}
