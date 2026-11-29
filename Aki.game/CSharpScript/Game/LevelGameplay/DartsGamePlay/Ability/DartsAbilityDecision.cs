using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public sealed class DartsAbilityDecision
{
	public EDartsActionKind ActionKind { get; internal set; }

	public int ProjectileCount { get; internal set; } = 1;

	public DartsTargetZone? ForcedTarget { get; internal set; }

	public DartsBoardLocal? ForcedBoardLocal { get; internal set; }

	public int? ForcedRawScore { get; internal set; }

	public int MirrorPlayerLastTargetCount { get; internal set; }

	public string? MirrorPlayerLastTargetAbilityId { get; internal set; }

	public IReadOnlyList<string> TriggeredAbilityIds { get; internal set; } = Array.Empty<string>();
}
