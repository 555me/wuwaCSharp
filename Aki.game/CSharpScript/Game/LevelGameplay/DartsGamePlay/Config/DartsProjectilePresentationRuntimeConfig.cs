using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsProjectilePresentationRuntimeConfig
{
	public const int DefaultActorPoolCapacity = 6;

	public required FVector ProjectileSpawnOffsetCameraLocalCm
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public required float ProjectileFlightDurationSeconds { get; init; }

	public required float ProjectileArcHeightCm { get; init; }

	public required float ProjectileMissContinueSeconds { get; init; }

	public required int ProjectileActorPoolCapacity { get; init; }

	public required float ProjectileScale { get; init; }
}
