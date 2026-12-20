#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSimulation")]
[UnrealStructLayout(1936, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1936)]
public class AKuroNiagaraFishSimulation : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSimulation";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUsingGpuSimulation;

	internal static int __PropertyOffset_bReactToPlayerAttacks;

	internal static int __PropertyOffset_AttackDetectionRadius;

	internal static int __PropertyOffset_AttackFleeDuration;

	internal static int __PropertyOffset_AttackRecoveryDuration;

	internal static int __PropertyOffset_AttackSpeedBoost;

	internal static int __PropertyOffset_AttackFleeWeight;

	internal static int __PropertyOffset_CpuSimulationRate;

	internal static int __PropertyOffset_DistanceLOD;

	private FKuroNiagaraFishDistanceLODSettings? _DistanceLOD;

	internal static int __PropertyOffset_CurrentDistanceLODTier;

	internal static int __PropertyOffset_EffectiveSimulationRate;

	internal static int __PropertyOffset_DistanceToObserver;

	internal static int __PropertyOffset_LastSimulationStepCount;

	internal static int __PropertyOffset_bOffscreenThrottled;

	internal static int __PropertyOffset_bSimulationSuspended;

	internal static int __PropertyOffset_bWaitingForResumeResult;

	internal static int __PropertyOffset_bOcclusionSuspended;

	internal static int __PropertyOffset_bRenderingInBatch;

	internal static int __PropertyOffset_bAllowBatching;

	internal static int __PropertyOffset_BatchMaxDistance;

	internal static int __PropertyOffset_bIdleAvoidPlayer;

	internal static int __PropertyOffset_PlayerFleeRadius;

	internal static int __PropertyOffset_PlayerAvoidanceTarget;

	internal static int __PropertyOffset_bFleeWhileFollowing;

	internal static int __PropertyOffset_bFleeWhileOrbiting;

	internal static int __PropertyOffset_bEnableObstacleAvoidance;

	internal static int __PropertyOffset_bAvoidPlayerCapsule;

	internal static int __PropertyOffset_AvoidanceLookAhead;

	internal static int __PropertyOffset_AvoidanceMargin;

	internal static int __PropertyOffset_AvoidanceWeight;

	internal static int __PropertyOffset_FishCollisionRadius;

	internal static int __PropertyOffset_FishSpacingScale;

	internal static int __PropertyOffset_bEnableWorldQueries;

	internal static int __PropertyOffset_WorldQueriesPerFrame;

	internal static int __PropertyOffset_ObstacleChannel;

	internal static int __PropertyOffset_QueryCacheLifetime;

	internal static int __PropertyOffset_LastWorldQueryCount;

	internal static int __PropertyOffset_LastFleeingFishCount;

	internal static int __PropertyOffset_bUseNiagaraBoids;

	internal static int __PropertyOffset_bPreviewNiagaraBoidsInEditor;

	internal static int __PropertyOffset_bNiagaraUseDefaultOrbitPath;

	internal static int __PropertyOffset_NiagaraFishCount;

	internal static int __PropertyOffset_NiagaraFishComponent;

	internal static int __PropertyOffset_NiagaraBoidsSettings;

	private FKuroNiagaraFishSettings? _NiagaraBoidsSettings;

	internal static int __PropertyOffset_NiagaraMaxTurnRateDegreesPerSecond;

	internal static int __PropertyOffset_NiagaraBehaviorState;

	internal static int __PropertyOffset_NiagaraTransitionDuration;

	internal static int __PropertyOffset_bNiagaraFollowPlayer;

	internal static int __PropertyOffset_NiagaraFollowActor;

	internal static int __PropertyOffset_NiagaraFollowTarget;

	internal static int __PropertyOffset_NiagaraIdleCenter;

	internal static int __PropertyOffset_NiagaraOrbitPath;

	internal static int __PropertyOffset_NiagaraSpawnExtent;

	internal static int __PropertyOffset_NiagaraIdleExtent;

	internal static int __PropertyOffset_NiagaraFollowExtent;

	internal static int __PropertyOffset_bNiagaraFollowInRearFormation;

	internal static int __PropertyOffset_NiagaraFollowFormationWidth;

	internal static int __PropertyOffset_NiagaraFollowFormationLength;

	internal static int __PropertyOffset_NiagaraFollowFormationHeight;

	internal static int __PropertyOffset_NiagaraFollowFormationDistance;

	internal static int __PropertyOffset_NiagaraIdleFrequency;

	internal static int __PropertyOffset_NiagaraFollowStrength;

	internal static int __PropertyOffset_FollowMaxSpeed;

	internal static int __PropertyOffset_FollowDistanceSpeedCoefficient;

	internal static int __PropertyOffset_FollowDistanceMaxSpeedMultiplier;

	internal static int __PropertyOffset_NiagaraOrbitSpeed;

	internal static int __PropertyOffset_NiagaraOrbitCaptureStrength;

	internal static int __PropertyOffset_NiagaraOrbitDirection;

	internal static int __PropertyOffset_NiagaraOrbitTrackWidth;

	internal static int __PropertyOffset_NiagaraOrbitTrackHeight;

	internal static int __PropertyOffset_NiagaraOrbitOpenFadeDistance;

	internal static int __PropertyOffset_bNiagaraOrbitFillPath;

	internal static int __PropertyOffset_NiagaraOrbitSpacingJitter;

	internal static int __PropertyOffset_NiagaraOrbitSpacingStrength;

	internal static int __PropertyOffset_NiagaraSpeedVariation;

	internal static int __PropertyOffset_NiagaraSlotWander;

	internal static int __PropertyOffset_NiagaraSlotWanderFrequency;

	internal static int __PropertyOffset_NiagaraFollowArrivalSoftness;

	public unsafe bool bUsingGpuSimulation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUsingGpuSimulation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUsingGpuSimulation) = value;
		}
	}

	public unsafe bool bReactToPlayerAttacks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacks) = value;
		}
	}

	public unsafe float AttackDetectionRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttackDetectionRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttackDetectionRadius) = value;
		}
	}

	public unsafe float AttackFleeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttackFleeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttackFleeDuration) = value;
		}
	}

	public unsafe float AttackRecoveryDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttackRecoveryDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttackRecoveryDuration) = value;
		}
	}

	public unsafe float AttackSpeedBoost
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttackSpeedBoost);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttackSpeedBoost) = value;
		}
	}

	public unsafe float AttackFleeWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttackFleeWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttackFleeWeight) = value;
		}
	}

	public unsafe float CpuSimulationRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CpuSimulationRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CpuSimulationRate) = value;
		}
	}

	public FKuroNiagaraFishDistanceLODSettings DistanceLOD
	{
		get
		{
			FastCheckIsValid();
			return _DistanceLOD ?? (_DistanceLOD = new FKuroNiagaraFishDistanceLODSettings(NativePtr + __PropertyOffset_DistanceLOD, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishDistanceLODSettings.StaticStruct(), NativePtr + __PropertyOffset_DistanceLOD, value.NativePtr);
		}
	}

	public unsafe int CurrentDistanceLODTier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentDistanceLODTier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentDistanceLODTier) = value;
		}
	}

	public unsafe float EffectiveSimulationRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EffectiveSimulationRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EffectiveSimulationRate) = value;
		}
	}

	public unsafe float DistanceToObserver
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceToObserver);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceToObserver) = value;
		}
	}

	public unsafe int LastSimulationStepCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastSimulationStepCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastSimulationStepCount) = value;
		}
	}

	public unsafe bool bOffscreenThrottled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOffscreenThrottled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOffscreenThrottled) = value;
		}
	}

	public unsafe bool bSimulationSuspended
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSimulationSuspended);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSimulationSuspended) = value;
		}
	}

	public unsafe bool bWaitingForResumeResult
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWaitingForResumeResult);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWaitingForResumeResult) = value;
		}
	}

	public unsafe bool bOcclusionSuspended
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOcclusionSuspended);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOcclusionSuspended) = value;
		}
	}

	public unsafe bool bRenderingInBatch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderingInBatch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderingInBatch) = value;
		}
	}

	public unsafe bool bAllowBatching
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowBatching);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowBatching) = value;
		}
	}

	public unsafe float BatchMaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BatchMaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BatchMaxDistance) = value;
		}
	}

	public unsafe bool bIdleAvoidPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayer) = value;
		}
	}

	public unsafe float PlayerFleeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayerFleeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayerFleeRadius) = value;
		}
	}

	public unsafe AActor? PlayerAvoidanceTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_PlayerAvoidanceTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PlayerAvoidanceTarget), value);
		}
	}

	public unsafe bool bFleeWhileFollowing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFleeWhileFollowing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFleeWhileFollowing) = value;
		}
	}

	public unsafe bool bFleeWhileOrbiting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFleeWhileOrbiting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFleeWhileOrbiting) = value;
		}
	}

	public unsafe bool bEnableObstacleAvoidance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableObstacleAvoidance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableObstacleAvoidance) = value;
		}
	}

	public unsafe bool bAvoidPlayerCapsule
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAvoidPlayerCapsule);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAvoidPlayerCapsule) = value;
		}
	}

	public unsafe float AvoidanceLookAhead
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceLookAhead);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceLookAhead) = value;
		}
	}

	public unsafe float AvoidanceMargin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceMargin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceMargin) = value;
		}
	}

	public unsafe float AvoidanceWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceWeight) = value;
		}
	}

	public unsafe float FishCollisionRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FishCollisionRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FishCollisionRadius) = value;
		}
	}

	public unsafe float FishSpacingScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FishSpacingScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FishSpacingScale) = value;
		}
	}

	public unsafe bool bEnableWorldQueries
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableWorldQueries);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableWorldQueries) = value;
		}
	}

	public unsafe int WorldQueriesPerFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WorldQueriesPerFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WorldQueriesPerFrame) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> ObstacleChannel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ObstacleChannel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ObstacleChannel) = value;
		}
	}

	public unsafe float QueryCacheLifetime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QueryCacheLifetime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QueryCacheLifetime) = value;
		}
	}

	public unsafe int LastWorldQueryCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastWorldQueryCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastWorldQueryCount) = value;
		}
	}

	public unsafe int LastFleeingFishCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastFleeingFishCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastFleeingFishCount) = value;
		}
	}

	public unsafe bool bUseNiagaraBoids
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseNiagaraBoids);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseNiagaraBoids) = value;
		}
	}

	public unsafe bool bPreviewNiagaraBoidsInEditor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPreviewNiagaraBoidsInEditor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPreviewNiagaraBoidsInEditor) = value;
		}
	}

	public unsafe bool bNiagaraUseDefaultOrbitPath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNiagaraUseDefaultOrbitPath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNiagaraUseDefaultOrbitPath) = value;
		}
	}

	public unsafe int NiagaraFishCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NiagaraFishCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NiagaraFishCount) = value;
		}
	}

	public unsafe UNiagaraComponent? NiagaraFishComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_NiagaraFishComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraFishComponent), value);
		}
	}

	public FKuroNiagaraFishSettings NiagaraBoidsSettings
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraBoidsSettings ?? (_NiagaraBoidsSettings = new FKuroNiagaraFishSettings(NativePtr + __PropertyOffset_NiagaraBoidsSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSettings.StaticStruct(), NativePtr + __PropertyOffset_NiagaraBoidsSettings, value.NativePtr);
		}
	}

	public unsafe float NiagaraMaxTurnRateDegreesPerSecond
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraMaxTurnRateDegreesPerSecond);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraMaxTurnRateDegreesPerSecond) = value;
		}
	}

	public unsafe int NiagaraBehaviorState
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NiagaraBehaviorState);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NiagaraBehaviorState) = value;
		}
	}

	public unsafe float NiagaraTransitionDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraTransitionDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraTransitionDuration) = value;
		}
	}

	public unsafe bool bNiagaraFollowPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNiagaraFollowPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNiagaraFollowPlayer) = value;
		}
	}

	public unsafe AActor? NiagaraFollowActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_NiagaraFollowActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraFollowActor), value);
		}
	}

	public unsafe USceneComponent? NiagaraFollowTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_NiagaraFollowTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraFollowTarget), value);
		}
	}

	public unsafe USceneComponent? NiagaraIdleCenter
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_NiagaraIdleCenter));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraIdleCenter), value);
		}
	}

	public unsafe USplineComponent? NiagaraOrbitPath
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_NiagaraOrbitPath));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraOrbitPath), value);
		}
	}

	public unsafe FVector NiagaraSpawnExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NiagaraSpawnExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NiagaraSpawnExtent) = value;
		}
	}

	public unsafe FVector NiagaraIdleExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NiagaraIdleExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NiagaraIdleExtent) = value;
		}
	}

	public unsafe FVector NiagaraFollowExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NiagaraFollowExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NiagaraFollowExtent) = value;
		}
	}

	public unsafe bool bNiagaraFollowInRearFormation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNiagaraFollowInRearFormation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNiagaraFollowInRearFormation) = value;
		}
	}

	public unsafe float NiagaraFollowFormationWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationWidth) = value;
		}
	}

	public unsafe float NiagaraFollowFormationLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationLength) = value;
		}
	}

	public unsafe float NiagaraFollowFormationHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationHeight) = value;
		}
	}

	public unsafe float NiagaraFollowFormationDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowFormationDistance) = value;
		}
	}

	public unsafe float NiagaraIdleFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraIdleFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraIdleFrequency) = value;
		}
	}

	public unsafe float NiagaraFollowStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowStrength) = value;
		}
	}

	public unsafe float FollowMaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowMaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowMaxSpeed) = value;
		}
	}

	public unsafe float FollowDistanceSpeedCoefficient
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowDistanceSpeedCoefficient);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowDistanceSpeedCoefficient) = value;
		}
	}

	public unsafe float FollowDistanceMaxSpeedMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowDistanceMaxSpeedMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowDistanceMaxSpeedMultiplier) = value;
		}
	}

	public unsafe float NiagaraOrbitSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpeed) = value;
		}
	}

	public unsafe float NiagaraOrbitCaptureStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitCaptureStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitCaptureStrength) = value;
		}
	}

	public unsafe float NiagaraOrbitDirection
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitDirection);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitDirection) = value;
		}
	}

	public unsafe float NiagaraOrbitTrackWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitTrackWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitTrackWidth) = value;
		}
	}

	public unsafe float NiagaraOrbitTrackHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitTrackHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitTrackHeight) = value;
		}
	}

	public unsafe float NiagaraOrbitOpenFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitOpenFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitOpenFadeDistance) = value;
		}
	}

	public unsafe bool bNiagaraOrbitFillPath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNiagaraOrbitFillPath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNiagaraOrbitFillPath) = value;
		}
	}

	public unsafe float NiagaraOrbitSpacingJitter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpacingJitter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpacingJitter) = value;
		}
	}

	public unsafe float NiagaraOrbitSpacingStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpacingStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraOrbitSpacingStrength) = value;
		}
	}

	public unsafe float NiagaraSpeedVariation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraSpeedVariation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraSpeedVariation) = value;
		}
	}

	public unsafe float NiagaraSlotWander
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraSlotWander);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraSlotWander) = value;
		}
	}

	public unsafe float NiagaraSlotWanderFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraSlotWanderFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraSlotWanderFrequency) = value;
		}
	}

	public unsafe float NiagaraFollowArrivalSoftness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NiagaraFollowArrivalSoftness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NiagaraFollowArrivalSoftness) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroNiagaraFishSimulation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroNiagaraFishSimulation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool TriggerAttackFlee(FVector WorldPosition, FVector Direction, float Radius = 0f, float Strength = 1f, int EventId = 0)
	{
		return __TriggerAttackFlee_Internal(NativePtr, WorldPosition, Direction, Radius, Strength, EventId);
	}

	public void StopAllFishEffects(bool bImmediate = false)
	{
		__StopAllFishEffects_Internal(NativePtr, bImmediate);
	}

	public void SetNiagaraBoidsBehavior(int NewState)
	{
		__SetNiagaraBoidsBehavior_Internal(NativePtr, NewState);
	}

	public bool SetFishEffect(FGameplayTag Tag, bool bEnabled)
	{
		return __SetFishEffect_Internal(NativePtr, Tag, bEnabled);
	}

	public void SetDissolveProgress(float Progress)
	{
		__SetDissolveProgress_Internal(NativePtr, Progress);
	}

	public bool PlayFishEffect(FGameplayTag Tag, float Duration = -1f)
	{
		return __PlayFishEffect_Internal(NativePtr, Tag, Duration);
	}

	public static void NotifyPlayerAttackFromActor(AActor? Attacker, int EventId = 0)
	{
		__NotifyPlayerAttackFromActor_Internal(Attacker?.NativePtr ?? IntPtr.Zero, EventId);
	}

	public static void NotifyPlayerAttack(UObject? WorldContext, FVector WorldPosition, FVector Direction, int EventId = 0)
	{
		__NotifyPlayerAttack_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, WorldPosition, Direction, EventId);
	}

	public bool IsFishEffectActive(FGameplayTag Tag)
	{
		return __IsFishEffectActive_Internal(NativePtr, Tag);
	}

	public bool IsAttackFleeActive()
	{
		return __IsAttackFleeActive_Internal(NativePtr);
	}

	public int GetNiagaraBoidsCount()
	{
		return __GetNiagaraBoidsCount_Internal(NativePtr);
	}

	public bool GetNiagaraBoidData(int Index, ref FKuroNiagaraFishData? OutData)
	{
		return __GetNiagaraBoidData_Internal(NativePtr, Index, (OutData ?? new FKuroNiagaraFishData()).NativePtr);
	}

	public float GetFishEffectStrength(FGameplayTag Tag)
	{
		return __GetFishEffectStrength_Internal(NativePtr, Tag);
	}

	public float GetDissolveProgress()
	{
		return __GetDissolveProgress_Internal(NativePtr);
	}

	public bool DidNiagaraBoidsUseSpatialGrid()
	{
		return __DidNiagaraBoidsUseSpatialGrid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TriggerAttackFlee_Internal(nint @this, FVector WorldPosition, FVector Direction, float Radius, float Strength, int EventId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllFishEffects_Internal(nint @this, bool bImmediate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraBoidsBehavior_Internal(nint @this, int NewState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetFishEffect_Internal(nint @this, FGameplayTag Tag, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDissolveProgress_Internal(nint @this, float Progress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PlayFishEffect_Internal(nint @this, FGameplayTag Tag, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyPlayerAttackFromActor_Internal(nint Attacker, int EventId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyPlayerAttack_Internal(nint WorldContext, FVector WorldPosition, FVector Direction, int EventId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFishEffectActive_Internal(nint @this, FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAttackFleeActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNiagaraBoidsCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetNiagaraBoidData_Internal(nint @this, int Index, nint OutData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFishEffectStrength_Internal(nint @this, FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDissolveProgress_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DidNiagaraBoidsUseSpatialGrid_Internal(nint @this);

	static AKuroNiagaraFishSimulation()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSimulation");
	}

	protected AKuroNiagaraFishSimulation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
