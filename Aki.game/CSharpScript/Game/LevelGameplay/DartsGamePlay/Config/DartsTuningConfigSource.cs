using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsTuningConfigSource
{
	public required int ConfigVersion { get; init; }

	public required int HelpId { get; init; }

	public required float PlayerThrowDartDuration { get; init; }

	public required float ExchangeTurnDuration { get; init; }

	public required float SettlementDuration { get; init; }

	public required float MaterialHitDurationSeconds { get; init; }

	public required float MaterialRefreshDurationSeconds { get; init; }

	public required FVector PlayableRolePrepareCameraOffsetCm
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

	public required FTransform PrepareViewCameraRelativeTransform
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

	public required float PrepareViewCameraFOV { get; init; }

	public required DartsMotionQteRuntimeConfig MotionQte { get; init; }

	public required DartsAiRuntimeConfig Ai { get; init; }

	public required DartsProjectilePresentationRuntimeConfig ProjectilePresentation { get; init; }

	public required List<DartsDartRuntimeConfig> Darts { get; init; }

	public required DartsBoardGeometryConfig BoardGeometry { get; init; }

	public required DartsBoardLayoutRuntimeConfig BoardLayout { get; init; }

	public required DartsDebugPresentationRuntimeConfig DebugPresentation { get; init; }
}
