using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsConfigValidator
{
	public static DartsConfigValidationResult Validate(DartsTuningConfigSource source)
	{
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		List<string> warnings = new List<string>();
		if (source.MotionQte == null)
		{
			list.Add("MotionQte is required");
		}
		if (source.DebugPresentation == null)
		{
			list.Add("DebugPresentation is required");
		}
		if (source.BoardGeometry == null)
		{
			list.Add("BoardGeometry is required");
		}
		if (source.BoardLayout == null)
		{
			list.Add("BoardLayout is required");
		}
		if (source.Darts == null || source.Darts.Count == 0)
		{
			list.Add("Darts must contain at least one entry");
		}
		if (source.Ai == null)
		{
			list.Add("Ai is required");
		}
		if (source.ProjectilePresentation == null)
		{
			list.Add("ProjectilePresentation is required");
		}
		if (list.Count > 0)
		{
			return new DartsConfigValidationResult
			{
				IsValid = false,
				Errors = list,
				Warnings = warnings
			};
		}
		CheckNonNegative(list, "PlayerThrowDartDuration", source.PlayerThrowDartDuration);
		CheckNonNegative(list, "ExchangeTurnDuration", source.ExchangeTurnDuration);
		CheckNonNegative(list, "SettlementDuration", source.SettlementDuration);
		CheckNonNegative(list, "MaterialHitDurationSeconds", source.MaterialHitDurationSeconds);
		CheckNonNegative(list, "MaterialRefreshDurationSeconds", source.MaterialRefreshDurationSeconds);
		if (source.HelpId <= 0)
		{
			list.Add($"HelpId must be positive, actual={source.HelpId}");
		}
		DartsBoardLayoutRuntimeConfig boardLayout = source.BoardLayout;
		CheckPositive(list, "LogicalBoardDiameterMm", boardLayout.LogicalBoardDiameterMm);
		CheckPositive(list, "ModelOuterDiameterMm", boardLayout.ModelOuterDiameterMm);
		CheckPositive(list, "ModelDecorationOuterDiameterMm", boardLayout.ModelDecorationOuterDiameterMm);
		if (boardLayout.ModelDecorationOuterDiameterMm < boardLayout.ModelOuterDiameterMm)
		{
			list.Add("ModelDecorationOuterDiameterMm must not be smaller than ModelOuterDiameterMm");
		}
		CheckRange(list, "BoardRadiusRatio", boardLayout.BoardRadiusRatio, float.Epsilon, 0.5f);
		CheckNonNegative(list, "SafeZonePaddingPx", boardLayout.SafeZonePaddingPx);
		CheckRange(list, "BoardCenterNormalizedX", boardLayout.BoardCenterNormalizedX, 0f, 1f);
		CheckRange(list, "BoardCenterNormalizedY", boardLayout.BoardCenterNormalizedY, 0f, 1f);
		if (MathF.Abs(boardLayout.BoardCenterNormalizedX - 0.5f) > 0.0001f || MathF.Abs(boardLayout.BoardCenterNormalizedY - 0.5f) > 0.0001f)
		{
			list.Add("BoardCenterNormalizedX/Y must be 0.5 while the camera is constrained to the board normal axis");
		}
		CheckRange(list, "CameraFovDegrees", boardLayout.CameraFovDegrees, 1f, 170f);
		CheckNonNegative(list, "ProjectionTolerancePx", boardLayout.ProjectionTolerancePx);
		CheckNonNegative(list, "ProjectionToleranceRatio", boardLayout.ProjectionToleranceRatio);
		if (boardLayout.ProjectionTolerancePx <= 0f && boardLayout.ProjectionToleranceRatio <= 0f)
		{
			list.Add("ProjectionTolerancePx or ProjectionToleranceRatio must be positive");
		}
		FVector playableRolePrepareCameraOffsetCm = source.PlayableRolePrepareCameraOffsetCm;
		if (!double.IsFinite(playableRolePrepareCameraOffsetCm.X) || !double.IsFinite(playableRolePrepareCameraOffsetCm.Y) || !double.IsFinite(playableRolePrepareCameraOffsetCm.Z))
		{
			list.Add("PlayableRolePrepareCameraOffsetCm must contain finite values");
		}
		FTransform prepareViewCameraRelativeTransform = source.PrepareViewCameraRelativeTransform;
		FVector translation = prepareViewCameraRelativeTransform.GetTranslation();
		FQuat rotation = prepareViewCameraRelativeTransform.GetRotation();
		FVector scale3D = prepareViewCameraRelativeTransform.GetScale3D();
		if (!double.IsFinite(translation.X) || !double.IsFinite(translation.Y) || !double.IsFinite(translation.Z) || !double.IsFinite(rotation.X) || !double.IsFinite(rotation.Y) || !double.IsFinite(rotation.Z) || !double.IsFinite(rotation.W) || !double.IsFinite(scale3D.X) || !double.IsFinite(scale3D.Y) || !double.IsFinite(scale3D.Z))
		{
			list.Add("PrepareViewCameraRelativeTransform must contain finite values");
		}
		CheckRange(list, "PrepareViewCameraFOV", source.PrepareViewCameraFOV, 1f, 170f);
		DartsBoardGeometryConfig boardGeometry = source.BoardGeometry;
		if (!float.IsFinite(boardGeometry.InnerBullRadiusMm) || !float.IsFinite(boardGeometry.OuterBullRadiusMm) || !float.IsFinite(boardGeometry.TripleInnerMm) || !float.IsFinite(boardGeometry.TripleOuterMm) || !float.IsFinite(boardGeometry.DoubleInnerMm) || !float.IsFinite(boardGeometry.DoubleOuterMm) || boardGeometry.InnerBullRadiusMm <= 0f || boardGeometry.InnerBullRadiusMm >= boardGeometry.OuterBullRadiusMm || boardGeometry.OuterBullRadiusMm >= boardGeometry.TripleInnerMm || boardGeometry.TripleInnerMm >= boardGeometry.TripleOuterMm || boardGeometry.TripleOuterMm >= boardGeometry.DoubleInnerMm || boardGeometry.DoubleInnerMm >= boardGeometry.DoubleOuterMm || boardGeometry.DoubleOuterMm > boardGeometry.BoardRadiusMm)
		{
			list.Add("Board radii must satisfy 0 < InnerBull < OuterBull < TripleInner < TripleOuter < DoubleInner < DoubleOuter <= LogicalBoardRadius");
		}
		CheckNonNegative(list, "CanonicalPointBoundaryPaddingMm", boardGeometry.CanonicalPointBoundaryPaddingMm);
		DartsMotionQteRuntimeConfig motionQte = source.MotionQte;
		if (!float.IsFinite(motionQte.AimDeadZone) || motionQte.AimDeadZone < 0f || motionQte.AimDeadZone >= 1f)
		{
			list.Add("AimDeadZone must be in [0, 1)");
		}
		CheckPositive(list, "RandomMoveSpeedMouseMmPerSecond", motionQte.RandomMoveSpeedMouseMmPerSecond);
		CheckPositive(list, "RandomMoveSpeedJoystickMmPerSecond", motionQte.RandomMoveSpeedJoystickMmPerSecond);
		CheckPositive(list, "RandomDirectionIntervalMinSeconds", motionQte.RandomDirectionIntervalMinSeconds);
		CheckPositive(list, "RandomDirectionIntervalMaxSeconds", motionQte.RandomDirectionIntervalMaxSeconds);
		CheckPositive(list, "RandomTurnSpeedDegreesPerSecond", motionQte.RandomTurnSpeedDegreesPerSecond);
		CheckRange(list, "RandomDirectionMaxChangeDegrees", motionQte.RandomDirectionMaxChangeDegrees, 0f, 180f);
		CheckRange(list, "RandomBoundarySteerDistanceMm", motionQte.RandomBoundarySteerDistanceMm, 0f, boardGeometry.BoardRadiusMm);
		CheckPositive(list, "MouseDeltaSensitivityMm", motionQte.MouseDeltaSensitivityMm);
		CheckRange(list, "MouseInputWeight", motionQte.MouseInputWeight, 0f, 1f);
		CheckNonNegative(list, "MouseIntentHoldSeconds", motionQte.MouseIntentHoldSeconds);
		CheckRange(list, "GamepadInputWeight", motionQte.GamepadInputWeight, 0f, 1f);
		CheckRange(list, "MobileInputWeight", motionQte.MobileInputWeight, 0f, 1f);
		CheckPositive(list, "GamepadAimScale", motionQte.GamepadAimScale);
		CheckPositive(list, "MobileAimScale", motionQte.MobileAimScale);
		CheckPositive(list, "StickResponseExponent", motionQte.StickResponseExponent);
		CheckRange(list, "FullPullBlendStart", motionQte.FullPullBlendStart, 0f, 1f);
		CheckPositive(list, "SnapToRandomSpeedMmPerSecond", motionQte.SnapToRandomSpeedMmPerSecond);
		CheckNonNegative(list, "SnapDistanceEpsilonMm", motionQte.SnapDistanceEpsilonMm);
		CheckPositive(list, "AimSimulationStepSeconds", motionQte.AimSimulationStepSeconds);
		CheckRange(list, "PerfectWindowRatio", motionQte.PerfectWindowRatio, 0f, 1f);
		CheckRange(list, "GoodWindowRatio", motionQte.GoodWindowRatio, 0f, 1f);
		CheckNonNegative(list, "ScatterRadiusPerfectMm", motionQte.ScatterRadiusPerfectMm);
		CheckNonNegative(list, "ScatterRadiusGoodMm", motionQte.ScatterRadiusGoodMm);
		CheckNonNegative(list, "ScatterRadiusBadMm", motionQte.ScatterRadiusBadMm);
		if (!float.IsFinite(motionQte.RandomInitialRadiusMinMm) || !float.IsFinite(motionQte.RandomInitialRadiusMaxMm) || motionQte.RandomInitialRadiusMinMm < 0f || motionQte.RandomInitialRadiusMinMm > motionQte.RandomInitialRadiusMaxMm || motionQte.RandomInitialRadiusMaxMm > boardGeometry.BoardRadiusMm)
		{
			list.Add($"Random initial radius must satisfy 0 <= Min <= Max <= {boardGeometry.BoardRadiusMm} mm");
		}
		if (motionQte.RandomDirectionIntervalMaxSeconds < motionQte.RandomDirectionIntervalMinSeconds)
		{
			list.Add("RandomDirectionIntervalMaxSeconds must not be smaller than RandomDirectionIntervalMinSeconds");
		}
		if (motionQte.SnapToRandomSpeedMmPerSecond <= motionQte.RandomMoveSpeedJoystickMmPerSecond)
		{
			list.Add("SnapToRandomSpeedMmPerSecond must be greater than RandomMoveSpeedJoystickMmPerSecond");
		}
		if (motionQte.PerfectWindowRatio >= motionQte.GoodWindowRatio)
		{
			list.Add("PerfectWindowRatio must be smaller than GoodWindowRatio");
		}
		if (motionQte.ScatterRadiusPerfectMm > motionQte.ScatterRadiusGoodMm || motionQte.ScatterRadiusGoodMm > motionQte.ScatterRadiusBadMm)
		{
			list.Add("Scatter radii must be non-decreasing from Perfect to Bad");
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DartsDartRuntimeConfig dart in source.Darts)
		{
			if (dart.DartId == 0 || hashSet.Contains(dart.DartId))
			{
				list.Add($"DartId must be non-zero and unique: {dart.DartId}");
			}
			hashSet.Add(dart.DartId);
			DartsValueResult<DartsResolvedDartConfig> dartsValueResult = DartsRuntimeConfigUtils.ResolveDartConfig(motionQte, dart);
			if (!dartsValueResult.Success)
			{
				list.Add(dartsValueResult.Message);
			}
		}
		DartsAiRuntimeConfig ai = source.Ai;
		if (ai.CheckoutMaxRemain <= 0)
		{
			list.Add("Ai.CheckoutMaxRemain must be positive");
		}
		if (ai.CatchUpScoreGap < 0)
		{
			list.Add("Ai.CatchUpScoreGap must be non-negative");
		}
		if (ai.CheckoutSearchMaxNodes <= 0 || ai.TargetSelectionMaxAttempts <= 0 || ai.AccuracySampleMaxAttempts <= 0 || ai.FinalRoundReplanMaxAttempts <= 0)
		{
			list.Add("AI search and sampling limits must be positive");
		}
		if (ai.MaxProjectilesPerAction < 3)
		{
			list.Add($"Ai.MaxProjectilesPerAction must be at least {3}");
		}
		CheckNonNegative(list, "Ai.AiActionIntervalSeconds", ai.AiActionIntervalSeconds);
		CheckPositive(list, "Ai.PresentationBarrierTimeoutSeconds", ai.PresentationBarrierTimeoutSeconds);
		DartsProjectilePresentationRuntimeConfig projectilePresentation = source.ProjectilePresentation;
		if (!double.IsFinite(projectilePresentation.ProjectileSpawnOffsetCameraLocalCm.X) || !double.IsFinite(projectilePresentation.ProjectileSpawnOffsetCameraLocalCm.Y) || !double.IsFinite(projectilePresentation.ProjectileSpawnOffsetCameraLocalCm.Z))
		{
			list.Add("ProjectileSpawnOffsetCameraLocalCm must contain finite values");
		}
		CheckPositive(list, "ProjectileFlightDurationSeconds", projectilePresentation.ProjectileFlightDurationSeconds);
		CheckNonNegative(list, "ProjectileArcHeightCm", projectilePresentation.ProjectileArcHeightCm);
		CheckNonNegative(list, "ProjectileMissContinueSeconds", projectilePresentation.ProjectileMissContinueSeconds);
		CheckPositive(list, "ProjectileScale", projectilePresentation.ProjectileScale);
		int num = ai.MaxProjectilesPerAction + 3;
		if (projectilePresentation.ProjectileActorPoolCapacity < num)
		{
			list.Add($"ProjectileActorPoolCapacity must cover MaxProjectilesPerAction and carry-over projectiles: minimum={num}");
		}
		return new DartsConfigValidationResult
		{
			IsValid = (list.Count == 0),
			Errors = list,
			Warnings = warnings
		};
	}

	private static void CheckRange(List<string> errors, string name, float value, float min, float max)
	{
		if (!float.IsFinite(value) || value < min || value > max)
		{
			errors.Add($"{name} must be in [{min}, {max}], actual={value}");
		}
	}

	private static void CheckPositive(List<string> errors, string name, float value)
	{
		if (!float.IsFinite(value) || value <= 0f)
		{
			errors.Add($"{name} must be positive, actual={value}");
		}
	}

	private static void CheckNonNegative(List<string> errors, string name, float value)
	{
		if (!float.IsFinite(value) || value < 0f)
		{
			errors.Add($"{name} must be non-negative, actual={value}");
		}
	}
}
