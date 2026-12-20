using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsDartVisualHandle
{
	public required EDartsSide Side { get; init; }

	public required int DartId { get; init; }

	public required UStaticMesh Mesh { get; init; }

	public required string HitEffectPath { get; init; }

	public required string TrailEffectPath { get; init; }
}
