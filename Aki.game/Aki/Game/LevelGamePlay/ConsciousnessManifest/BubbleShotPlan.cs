using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class BubbleShotPlan
{
	public int PlanId { get; set; }

	public required int SessionId { get; init; }

	public required int BarrierEntityId { get; init; }

	public required int BarrierGeneration { get; init; }

	public required int WorldVersion { get; init; }

	public required FVector AimOrigin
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

	public required FVector AimDirection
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

	public required FVectorDouble HitWorldPosition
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

	public required float HitT { get; init; }

	public required int HitSlot { get; init; }

	public required int AttachX { get; init; }

	public required int AttachY { get; init; }

	public required int AttachZ { get; init; }

	public required BPE_BubbleColor Color { get; init; }
}
