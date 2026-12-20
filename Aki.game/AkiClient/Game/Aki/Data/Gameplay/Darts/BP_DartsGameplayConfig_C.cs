using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.Darts;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/Darts/BP_DartsGameplayConfig.BP_DartsGameplayConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DartsGameplayConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/Darts/BP_DartsGameplayConfig.BP_DartsGameplayConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConfigVersion;

	internal static int __PropertyOffset_HelpId;

	internal static int __PropertyOffset_GamepadAimScale;

	internal static int __PropertyOffset_MobileAimScale;

	internal static int __PropertyOffset_AimDeadZone;

	internal static int __PropertyOffset_PerfectWindowRatio;

	internal static int __PropertyOffset_GoodWindowRatio;

	internal static int __PropertyOffset_QteCycleDurationSeconds;

	internal static int __PropertyOffset_ScatterRadiusPerfectMm;

	internal static int __PropertyOffset_ScatterRadiusGoodMm;

	internal static int __PropertyOffset_ScatterRadiusBadMm;

	internal static int __PropertyOffset_DartIds;

	private TArray<int>? _DartIds;

	internal static int __PropertyOffset_DartAimInnerRadiusOverrideMm;

	private TArray<float>? _DartAimInnerRadiusOverrideMm;

	internal static int __PropertyOffset_DartAimOuterRadiusOverrideMm;

	private TArray<float>? _DartAimOuterRadiusOverrideMm;

	internal static int __PropertyOffset_DartPerfectWindowOverrideRatio;

	private TArray<float>? _DartPerfectWindowOverrideRatio;

	internal static int __PropertyOffset_DartGoodWindowOverrideRatio;

	private TArray<float>? _DartGoodWindowOverrideRatio;

	internal static int __PropertyOffset_IsDebugMode;

	internal static int __PropertyOffset_MarkerSizePx;

	internal static int __PropertyOffset_ShowBoardRings;

	internal static int __PropertyOffset_ShowSectorNumbers;

	internal static int __PropertyOffset_ShowAimPoint;

	internal static int __PropertyOffset_ShowFinalPoint;

	internal static int __PropertyOffset_RandomInitialRadiusMinMm;

	internal static int __PropertyOffset_RandomInitialRadiusMaxMm;

	internal static int __PropertyOffset_RandomMoveSpeedMouseMmPerSecond;

	internal static int __PropertyOffset_RandomMoveSpeedJoystickMmPerSecond;

	internal static int __PropertyOffset_RandomDirectionIntervalMinSeconds;

	internal static int __PropertyOffset_RandomDirectionIntervalMaxSeconds;

	internal static int __PropertyOffset_RandomTurnSpeedDegreesPerSecond;

	internal static int __PropertyOffset_RandomDirectionMaxChangeDegrees;

	internal static int __PropertyOffset_RandomBoundarySteerDistanceMm;

	internal static int __PropertyOffset_MouseDeltaSensitivityMm;

	internal static int __PropertyOffset_MouseInputWeight;

	internal static int __PropertyOffset_MouseIntentHoldSeconds;

	internal static int __PropertyOffset_GamepadInputWeight;

	internal static int __PropertyOffset_MobileInputWeight;

	internal static int __PropertyOffset_StickResponseExponent;

	internal static int __PropertyOffset_FullPullBlendStart;

	internal static int __PropertyOffset_SnapToRandomSpeedMmPerSecond;

	internal static int __PropertyOffset_SnapDistanceEpsilonMm;

	internal static int __PropertyOffset_AimSimulationStepSeconds;

	internal static int __PropertyOffset_DartRandomMoveSpeedMouseOverride;

	private TArray<float>? _DartRandomMoveSpeedMouseOverride;

	internal static int __PropertyOffset_DartRandomMoveSpeedJoystickOverride;

	private TArray<float>? _DartRandomMoveSpeedJoystickOverride;

	internal static int __PropertyOffset_LogicalBoardDiameterMm;

	internal static int __PropertyOffset_ModelOuterDiameterMm;

	internal static int __PropertyOffset_ModelDecorationOuterDiameterMm;

	internal static int __PropertyOffset_BoardRadiusRatio;

	internal static int __PropertyOffset_SafeZonePaddingPx;

	internal static int __PropertyOffset_BoardCenterNormalizedX;

	internal static int __PropertyOffset_BoardCenterNormalizedY;

	internal static int __PropertyOffset_CameraFovDegrees;

	internal static int __PropertyOffset_ProjectionTolerancePx;

	internal static int __PropertyOffset_ProjectionToleranceRatio;

	internal static int __PropertyOffset_DoubleOuterRadiusMm;

	internal static int __PropertyOffset_DoubleInnerRadiusMm;

	internal static int __PropertyOffset_TripleOuterRadiusMm;

	internal static int __PropertyOffset_TripleInnerRadiusMm;

	internal static int __PropertyOffset_OuterBullRadiusMm;

	internal static int __PropertyOffset_InnerBullRadiusMm;

	internal static int __PropertyOffset_CatchUpScoreGap;

	internal static int __PropertyOffset_AiActionIntervalSeconds;

	internal static int __PropertyOffset_PresentationBarrierTimeoutSeconds;

	internal static int __PropertyOffset_EnablePlanTrace;

	internal static int __PropertyOffset_NeedRemainProjectile;

	internal static int __PropertyOffset_ProjectileSpawnOffsetCameraLocalCm;

	internal static int __PropertyOffset_PlayableRolePrepareCameraOffsetCm;

	internal static int __PropertyOffset_ProjectileFlightDurationSeconds;

	internal static int __PropertyOffset_ProjectileArcHeightCm;

	internal static int __PropertyOffset_ProjectileMissContinueSeconds;

	internal static int __PropertyOffset_ProjectileScale;

	internal static int __PropertyOffset_PlayerThrowDartDuration;

	internal static int __PropertyOffset_ExchangeTurnDuration;

	internal static int __PropertyOffset_SettlementDuration;

	internal static int __PropertyOffset_NanzhuIcon;

	internal static int __PropertyOffset_NvzhuIcon;

	internal static int __PropertyOffset_GreetingSeq;

	internal static int __PropertyOffset_ExchangeTurnSeq;

	internal static int __PropertyOffset_CheckoutSeq;

	internal static int __PropertyOffset_CheckoutMaleSeq;

	internal static int __PropertyOffset_VictorySeq;

	internal static int __PropertyOffset_DefeatSeq;

	internal static int __PropertyOffset_AimScoreTipChangePosLimitMm;

	internal static int __PropertyOffset_QteScaleBadPath;

	internal static int __PropertyOffset_QteScaleGoodPath;

	internal static int __PropertyOffset_QteScalePerfectPath;

	internal static int __PropertyOffset_QteBackgroundBadPath;

	internal static int __PropertyOffset_QteBackgroundGoodPath;

	internal static int __PropertyOffset_QteBackgroundPerfectPath;

	internal static int __PropertyOffset_MaterialHitDurationSeconds;

	internal static int __PropertyOffset_MaterialRefreshDurationSeconds;

	internal static int __PropertyOffset_DartMesh;

	private TArray<TSoftObjectPtr<UStaticMesh>>? _DartMesh;

	internal static int __PropertyOffset_DartHitFx;

	private TArray<TSoftObjectPtr<UPrimaryDataAsset>>? _DartHitFx;

	internal static int __PropertyOffset_DartTrailFx;

	private TArray<TSoftObjectPtr<UPrimaryDataAsset>>? _DartTrailFx;

	internal static int __PropertyOffset_PrepareViewCameraRelativeTransform;

	internal static int __PropertyOffset_PrepareViewCameraFOV;

	internal static int __PropertyOffset_DartGameScoreFrameYellow;

	internal static int __PropertyOffset_DartGameScoreFrameRed;

	internal static int __PropertyOffset_PlayerSkillDecorationPath;

	internal static int __PropertyOffset_OpponentSkillDecorationPath;

	internal static int __PropertyOffset_PlayerSkillFx;

	public unsafe int ConfigVersion
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigVersion);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigVersion) = value;
		}
	}

	public unsafe int HelpId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId) = value;
		}
	}

	public unsafe float GamepadAimScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadAimScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadAimScale) = value;
		}
	}

	public unsafe float MobileAimScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileAimScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileAimScale) = value;
		}
	}

	public unsafe float AimDeadZone
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimDeadZone);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimDeadZone) = value;
		}
	}

	public unsafe float PerfectWindowRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerfectWindowRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerfectWindowRatio) = value;
		}
	}

	public unsafe float GoodWindowRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GoodWindowRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GoodWindowRatio) = value;
		}
	}

	public unsafe float QteCycleDurationSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteCycleDurationSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteCycleDurationSeconds) = value;
		}
	}

	public unsafe float ScatterRadiusPerfectMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusPerfectMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusPerfectMm) = value;
		}
	}

	public unsafe float ScatterRadiusGoodMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusGoodMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusGoodMm) = value;
		}
	}

	public unsafe float ScatterRadiusBadMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusBadMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterRadiusBadMm) = value;
		}
	}

	public TArray<int> DartIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartIds ?? (_DartIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_DartIds, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(DartIds, value);
		}
	}

	public TArray<float> DartAimInnerRadiusOverrideMm
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartAimInnerRadiusOverrideMm ?? (_DartAimInnerRadiusOverrideMm = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartAimInnerRadiusOverrideMm, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartAimInnerRadiusOverrideMm, value);
		}
	}

	public TArray<float> DartAimOuterRadiusOverrideMm
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartAimOuterRadiusOverrideMm ?? (_DartAimOuterRadiusOverrideMm = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartAimOuterRadiusOverrideMm, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartAimOuterRadiusOverrideMm, value);
		}
	}

	public TArray<float> DartPerfectWindowOverrideRatio
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartPerfectWindowOverrideRatio ?? (_DartPerfectWindowOverrideRatio = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartPerfectWindowOverrideRatio, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartPerfectWindowOverrideRatio, value);
		}
	}

	public TArray<float> DartGoodWindowOverrideRatio
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartGoodWindowOverrideRatio ?? (_DartGoodWindowOverrideRatio = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartGoodWindowOverrideRatio, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartGoodWindowOverrideRatio, value);
		}
	}

	public unsafe bool IsDebugMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDebugMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDebugMode) = value;
		}
	}

	public unsafe float MarkerSizePx
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MarkerSizePx);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MarkerSizePx) = value;
		}
	}

	public unsafe bool ShowBoardRings
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowBoardRings);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowBoardRings) = value;
		}
	}

	public unsafe bool ShowSectorNumbers
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowSectorNumbers);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowSectorNumbers) = value;
		}
	}

	public unsafe bool ShowAimPoint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowAimPoint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowAimPoint) = value;
		}
	}

	public unsafe bool ShowFinalPoint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowFinalPoint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowFinalPoint) = value;
		}
	}

	public unsafe float RandomInitialRadiusMinMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomInitialRadiusMinMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomInitialRadiusMinMm) = value;
		}
	}

	public unsafe float RandomInitialRadiusMaxMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomInitialRadiusMaxMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomInitialRadiusMaxMm) = value;
		}
	}

	public unsafe float RandomMoveSpeedMouseMmPerSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomMoveSpeedMouseMmPerSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomMoveSpeedMouseMmPerSecond) = value;
		}
	}

	public unsafe float RandomMoveSpeedJoystickMmPerSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomMoveSpeedJoystickMmPerSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomMoveSpeedJoystickMmPerSecond) = value;
		}
	}

	public unsafe float RandomDirectionIntervalMinSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionIntervalMinSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionIntervalMinSeconds) = value;
		}
	}

	public unsafe float RandomDirectionIntervalMaxSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionIntervalMaxSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionIntervalMaxSeconds) = value;
		}
	}

	public unsafe float RandomTurnSpeedDegreesPerSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomTurnSpeedDegreesPerSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomTurnSpeedDegreesPerSecond) = value;
		}
	}

	public unsafe float RandomDirectionMaxChangeDegrees
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionMaxChangeDegrees);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDirectionMaxChangeDegrees) = value;
		}
	}

	public unsafe float RandomBoundarySteerDistanceMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomBoundarySteerDistanceMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomBoundarySteerDistanceMm) = value;
		}
	}

	public unsafe float MouseDeltaSensitivityMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseDeltaSensitivityMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseDeltaSensitivityMm) = value;
		}
	}

	public unsafe float MouseInputWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseInputWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseInputWeight) = value;
		}
	}

	public unsafe float MouseIntentHoldSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseIntentHoldSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MouseIntentHoldSeconds) = value;
		}
	}

	public unsafe float GamepadInputWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadInputWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadInputWeight) = value;
		}
	}

	public unsafe float MobileInputWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileInputWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileInputWeight) = value;
		}
	}

	public unsafe float StickResponseExponent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StickResponseExponent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StickResponseExponent) = value;
		}
	}

	public unsafe float FullPullBlendStart
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FullPullBlendStart);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FullPullBlendStart) = value;
		}
	}

	public unsafe float SnapToRandomSpeedMmPerSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnapToRandomSpeedMmPerSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnapToRandomSpeedMmPerSecond) = value;
		}
	}

	public unsafe float SnapDistanceEpsilonMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnapDistanceEpsilonMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnapDistanceEpsilonMm) = value;
		}
	}

	public unsafe float AimSimulationStepSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimSimulationStepSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimSimulationStepSeconds) = value;
		}
	}

	public TArray<float> DartRandomMoveSpeedMouseOverride
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartRandomMoveSpeedMouseOverride ?? (_DartRandomMoveSpeedMouseOverride = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartRandomMoveSpeedMouseOverride, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartRandomMoveSpeedMouseOverride, value);
		}
	}

	public TArray<float> DartRandomMoveSpeedJoystickOverride
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartRandomMoveSpeedJoystickOverride ?? (_DartRandomMoveSpeedJoystickOverride = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DartRandomMoveSpeedJoystickOverride, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DartRandomMoveSpeedJoystickOverride, value);
		}
	}

	public unsafe float LogicalBoardDiameterMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LogicalBoardDiameterMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LogicalBoardDiameterMm) = value;
		}
	}

	public unsafe float ModelOuterDiameterMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelOuterDiameterMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelOuterDiameterMm) = value;
		}
	}

	public unsafe float ModelDecorationOuterDiameterMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelDecorationOuterDiameterMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelDecorationOuterDiameterMm) = value;
		}
	}

	public unsafe float BoardRadiusRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardRadiusRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardRadiusRatio) = value;
		}
	}

	public unsafe float SafeZonePaddingPx
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SafeZonePaddingPx);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SafeZonePaddingPx) = value;
		}
	}

	public unsafe float BoardCenterNormalizedX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardCenterNormalizedX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardCenterNormalizedX) = value;
		}
	}

	public unsafe float BoardCenterNormalizedY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardCenterNormalizedY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoardCenterNormalizedY) = value;
		}
	}

	public unsafe float CameraFovDegrees
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFovDegrees);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFovDegrees) = value;
		}
	}

	public unsafe float ProjectionTolerancePx
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectionTolerancePx);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectionTolerancePx) = value;
		}
	}

	public unsafe float ProjectionToleranceRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectionToleranceRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectionToleranceRatio) = value;
		}
	}

	public unsafe float DoubleOuterRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleOuterRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleOuterRadiusMm) = value;
		}
	}

	public unsafe float DoubleInnerRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleInnerRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleInnerRadiusMm) = value;
		}
	}

	public unsafe float TripleOuterRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TripleOuterRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TripleOuterRadiusMm) = value;
		}
	}

	public unsafe float TripleInnerRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TripleInnerRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TripleInnerRadiusMm) = value;
		}
	}

	public unsafe float OuterBullRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterBullRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterBullRadiusMm) = value;
		}
	}

	public unsafe float InnerBullRadiusMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerBullRadiusMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerBullRadiusMm) = value;
		}
	}

	public unsafe float CatchUpScoreGap
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CatchUpScoreGap);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CatchUpScoreGap) = value;
		}
	}

	public unsafe float AiActionIntervalSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiActionIntervalSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiActionIntervalSeconds) = value;
		}
	}

	public unsafe float PresentationBarrierTimeoutSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PresentationBarrierTimeoutSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PresentationBarrierTimeoutSeconds) = value;
		}
	}

	public unsafe bool EnablePlanTrace
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePlanTrace);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePlanTrace) = value;
		}
	}

	public unsafe bool NeedRemainProjectile
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedRemainProjectile);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedRemainProjectile) = value;
		}
	}

	public unsafe FVector ProjectileSpawnOffsetCameraLocalCm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileSpawnOffsetCameraLocalCm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileSpawnOffsetCameraLocalCm), value);
		}
	}

	public unsafe FVector PlayableRolePrepareCameraOffsetCm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayableRolePrepareCameraOffsetCm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayableRolePrepareCameraOffsetCm), value);
		}
	}

	public unsafe float ProjectileFlightDurationSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileFlightDurationSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileFlightDurationSeconds) = value;
		}
	}

	public unsafe float ProjectileArcHeightCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileArcHeightCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileArcHeightCm) = value;
		}
	}

	public unsafe float ProjectileMissContinueSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileMissContinueSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileMissContinueSeconds) = value;
		}
	}

	public unsafe float ProjectileScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProjectileScale) = value;
		}
	}

	public unsafe float PlayerThrowDartDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerThrowDartDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerThrowDartDuration) = value;
		}
	}

	public unsafe float ExchangeTurnDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExchangeTurnDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExchangeTurnDuration) = value;
		}
	}

	public unsafe float SettlementDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SettlementDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SettlementDuration) = value;
		}
	}

	public TSoftObjectPtr<UTexture> NanzhuIcon
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_NanzhuIcon, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NanzhuIcon, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> NvzhuIcon
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_NvzhuIcon, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NvzhuIcon, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> GreetingSeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_GreetingSeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GreetingSeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> ExchangeTurnSeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_ExchangeTurnSeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ExchangeTurnSeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> CheckoutSeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_CheckoutSeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CheckoutSeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> CheckoutMaleSeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_CheckoutMaleSeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CheckoutMaleSeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> VictorySeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_VictorySeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_VictorySeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> DefeatSeq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_DefeatSeq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DefeatSeq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float AimScoreTipChangePosLimitMm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimScoreTipChangePosLimitMm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimScoreTipChangePosLimitMm) = value;
		}
	}

	public TSoftObjectPtr<UTexture> QteScaleBadPath
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_QteScaleBadPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteScaleBadPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> QteScaleGoodPath
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_QteScaleGoodPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteScaleGoodPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> QteScalePerfectPath
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_QteScalePerfectPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteScalePerfectPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> QteBackgroundBadPath
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundBadPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundBadPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> QteBackgroundGoodPath
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundGoodPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundGoodPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> QteBackgroundPerfectPath
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundPerfectPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_QteBackgroundPerfectPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float MaterialHitDurationSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialHitDurationSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialHitDurationSeconds) = value;
		}
	}

	public unsafe float MaterialRefreshDurationSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialRefreshDurationSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialRefreshDurationSeconds) = value;
		}
	}

	public TArray<TSoftObjectPtr<UStaticMesh>> DartMesh
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartMesh ?? (_DartMesh = new TArray<TSoftObjectPtr<UStaticMesh>>(((UnrealObject)this).NativePtr + __PropertyOffset_DartMesh, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UStaticMesh>>(DartMesh, value);
		}
	}

	public TArray<TSoftObjectPtr<UPrimaryDataAsset>> DartHitFx
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartHitFx ?? (_DartHitFx = new TArray<TSoftObjectPtr<UPrimaryDataAsset>>(((UnrealObject)this).NativePtr + __PropertyOffset_DartHitFx, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UPrimaryDataAsset>>(DartHitFx, value);
		}
	}

	public TArray<TSoftObjectPtr<UPrimaryDataAsset>> DartTrailFx
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DartTrailFx ?? (_DartTrailFx = new TArray<TSoftObjectPtr<UPrimaryDataAsset>>(((UnrealObject)this).NativePtr + __PropertyOffset_DartTrailFx, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UPrimaryDataAsset>>(DartTrailFx, value);
		}
	}

	public unsafe FTransform PrepareViewCameraRelativeTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareViewCameraRelativeTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareViewCameraRelativeTransform), value);
		}
	}

	public unsafe float PrepareViewCameraFOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareViewCameraFOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareViewCameraFOV) = value;
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> DartGameScoreFrameYellow
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_DartGameScoreFrameYellow, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DartGameScoreFrameYellow, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> DartGameScoreFrameRed
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_DartGameScoreFrameRed, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DartGameScoreFrameRed, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> PlayerSkillDecorationPath
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSkillDecorationPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSkillDecorationPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> OpponentSkillDecorationPath
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_OpponentSkillDecorationPath, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OpponentSkillDecorationPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> PlayerSkillFx
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSkillFx, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSkillFx, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/Darts/BP_DartsGameplayConfig.BP_DartsGameplayConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DartsGameplayConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DartsGameplayConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DartsGameplayConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
