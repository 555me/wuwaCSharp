using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsRuntimeConfig
{
	public required string SnapshotId { get; init; }

	public required int ConfigVersion { get; init; }

	public required int HelpId { get; init; }

	public required bool NeedRemainProjectile { get; init; }

	public required float PlayerThrowDartDuration { get; init; }

	public required float ExchangeTurnDuration { get; init; }

	public required float SettlementDuration { get; init; }

	public required float MaterialHitDurationSeconds { get; init; }

	public required float MaterialRefreshDurationSeconds { get; init; }

	public required string GreetingSequencePath { get; init; }

	public required string ExchangeTurnSequencePath { get; init; }

	public required string FemaleCheckoutSequencePath { get; init; }

	public required string MaleCheckoutSequencePath { get; init; }

	public required string VictorySequencePath { get; init; }

	public required string DefeatSequencePath { get; init; }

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

	public required DartsRuleRuntimeConfig Rule { get; init; }

	public required DartsBoardLayoutRuntimeConfig BoardLayout { get; init; }

	public required DartsAimPresentationRuntimeConfig AimPresentation { get; init; }

	public required DartsFlightConstants Flight { get; init; }

	public required DartsMotionQteRuntimeConfig MotionQte { get; init; }

	public required DartsAiRuntimeConfig Ai { get; init; }

	public required DartsCanonicalBoardLookup BoardLookup { get; init; }

	public required DartsCheckoutSolver CheckoutSolver { get; init; }

	public required DartsProjectilePresentationRuntimeConfig ProjectilePresentation { get; init; }

	public required string MalePlayerIconPath { get; init; }

	public required string FemalePlayerIconPath { get; init; }

	public required string PlayerSkillDecorationPath { get; init; }

	public required string OpponentSkillDecorationPath { get; init; }

	public required string PlayerSkillEffectPath { get; init; }

	public required Dictionary<int, DartsDartRuntimeConfig> DartsById { get; init; }

	public required Dictionary<int, DartsResolvedDartConfig> ResolvedDartsById { get; init; }

	public required Dictionary<int, DartsOpponentRuntimeConfig> CompetitorsById { get; init; }

	public required Dictionary<int, DartsSkillConfig> SkillsById { get; init; }

	public required Dictionary<int, DartsStrategyRuntimeConfig> StrategiesById { get; init; }

	public required DartsDebugPresentationRuntimeConfig DebugPresentation { get; init; }

	public DartsHoldBreathRuntimeConfig? HoldBreathSkill { get; init; }
}
