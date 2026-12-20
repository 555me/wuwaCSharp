using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public sealed class DartsAbilityCompileResult
{
	public required DartsCompiledAbilitySet? AbilitySet { get; init; }

	public required List<string> Errors { get; init; }
}
