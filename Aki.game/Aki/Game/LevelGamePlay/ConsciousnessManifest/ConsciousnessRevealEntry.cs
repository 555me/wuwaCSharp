using System;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessRevealEntry
{
	public required string TargetKey { get; init; }

	public int EntityId { get; init; }

	public Entity? Entity { get; init; }

	public AActor? Actor { get; init; }

	public required EConsciousnessRevealSource Source { get; init; }

	public required EConsciousnessRevealType Type { get; init; }

	public int SpecificScanType { get; init; }

	public Func<int, bool>? MatchSpecificScanType { get; init; }

	public required Func<Vector?> GetLocation { get; init; }

	public TryGetConsciousnessRevealBounds? TryGetScanBounds { get; init; }

	public required Action<bool> SetVisible { get; init; }

	public Action<int>? OnEnterRange { get; init; }

	public Action? OnLeaveRange { get; init; }

	public Func<object?>? GetTarget { get; init; }
}
