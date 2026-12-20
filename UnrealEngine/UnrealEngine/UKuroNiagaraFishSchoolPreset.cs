#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public class UKuroNiagaraFishSchoolPreset : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FishSystem;

	internal static int __PropertyOffset_FishSizeScale;

	internal static int __PropertyOffset_FishRandomScaleRange;

	internal static int __PropertyOffset_BoidsSettings;

	private FKuroNiagaraFishSettings? _BoidsSettings;

	internal static int __PropertyOffset_MaxTurnRate;

	internal static int __PropertyOffset_TransitionDuration;

	internal static int __PropertyOffset_SpeedVariation;

	internal static int __PropertyOffset_SlotWander;

	internal static int __PropertyOffset_SlotWanderFrequency;

	internal static int __PropertyOffset_IdleWanderFrequency;

	internal static int __PropertyOffset_FollowExtent;

	internal static int __PropertyOffset_bFollowInRearFormation;

	internal static int __PropertyOffset_FollowFormationWidth;

	internal static int __PropertyOffset_FollowFormationLength;

	internal static int __PropertyOffset_FollowFormationHeight;

	internal static int __PropertyOffset_FollowFormationDistance;

	internal static int __PropertyOffset_FollowDistanceSpeedCoefficient;

	internal static int __PropertyOffset_FollowDistanceMaxSpeedMultiplier;

	internal static int __PropertyOffset_FollowStrength;

	internal static int __PropertyOffset_FollowMaxSpeed;

	internal static int __PropertyOffset_bStopFollowingWhenTooFar;

	internal static int __PropertyOffset_MaxFollowDistance;

	internal static int __PropertyOffset_FollowDistanceGraceTime;

	internal static int __PropertyOffset_FollowArrivalSoftness;

	internal static int __PropertyOffset_FollowOffset;

	internal static int __PropertyOffset_bFollowOffsetInTargetSpace;

	internal static int __PropertyOffset_RejoinDistance;

	internal static int __PropertyOffset_bAutoRejoinTarget;

	internal static int __PropertyOffset_OrbitSpeed;

	internal static int __PropertyOffset_OrbitCaptureStrength;

	internal static int __PropertyOffset_OrbitDirection;

	internal static int __PropertyOffset_OrbitTrackWidth;

	internal static int __PropertyOffset_OrbitTrackHeight;

	internal static int __PropertyOffset_OrbitOpenFadeDistance;

	internal static int __PropertyOffset_bOrbitFillPath;

	internal static int __PropertyOffset_OrbitSpacingJitter;

	internal static int __PropertyOffset_OrbitSpacingStrength;

	internal static int __PropertyOffset_bIdleAvoidPlayer;

	internal static int __PropertyOffset_PlayerFleeRadius;

	internal static int __PropertyOffset_bFleeWhileFollowing;

	internal static int __PropertyOffset_bFleeWhileOrbiting;

	internal static int __PropertyOffset_bReactToPlayerAttacks;

	internal static int __PropertyOffset_AttackDetectionRadius;

	internal static int __PropertyOffset_AttackFleeDuration;

	internal static int __PropertyOffset_AttackRecoveryDuration;

	internal static int __PropertyOffset_AttackSpeedBoost;

	internal static int __PropertyOffset_AttackFleeWeight;

	internal static int __PropertyOffset_bEnableObstacleAvoidance;

	internal static int __PropertyOffset_bAvoidPlayerCapsule;

	internal static int __PropertyOffset_bEnableWorldQueries;

	internal static int __PropertyOffset_WorldQueriesPerFrame;

	internal static int __PropertyOffset_AvoidanceLookAhead;

	internal static int __PropertyOffset_AvoidanceMargin;

	internal static int __PropertyOffset_AvoidanceWeight;

	internal static int __PropertyOffset_FishCollisionRadius;

	internal static int __PropertyOffset_ObstacleChannel;

	internal static int __PropertyOffset_EffectChannels;

	private TArray<FKuroNiagaraFishEffectChannel>? _EffectChannels;

	internal static int __PropertyOffset_SimulationRate;

	internal static int __PropertyOffset_DistanceLOD;

	private FKuroNiagaraFishDistanceLODSettings? _DistanceLOD;

	internal static int __PropertyOffset_bAllowBatching;

	internal static int __PropertyOffset_BatchMaxDistance;

	public unsafe UNiagaraSystem? FishSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_FishSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FishSystem), value);
		}
	}

	public unsafe float FishSizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FishSizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FishSizeScale) = value;
		}
	}

	public unsafe FVector2D FishRandomScaleRange
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_FishRandomScaleRange);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_FishRandomScaleRange) = value;
		}
	}

	public FKuroNiagaraFishSettings BoidsSettings
	{
		get
		{
			FastCheckIsValid();
			return _BoidsSettings ?? (_BoidsSettings = new FKuroNiagaraFishSettings(NativePtr + __PropertyOffset_BoidsSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSettings.StaticStruct(), NativePtr + __PropertyOffset_BoidsSettings, value.NativePtr);
		}
	}

	public unsafe float MaxTurnRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTurnRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTurnRate) = value;
		}
	}

	public unsafe float TransitionDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TransitionDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TransitionDuration) = value;
		}
	}

	public unsafe float SpeedVariation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedVariation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedVariation) = value;
		}
	}

	public unsafe float SlotWander
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlotWander);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlotWander) = value;
		}
	}

	public unsafe float SlotWanderFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlotWanderFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlotWanderFrequency) = value;
		}
	}

	public unsafe float IdleWanderFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IdleWanderFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IdleWanderFrequency) = value;
		}
	}

	public unsafe FVector FollowExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_FollowExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_FollowExtent) = value;
		}
	}

	public unsafe bool bFollowInRearFormation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFollowInRearFormation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFollowInRearFormation) = value;
		}
	}

	public unsafe float FollowFormationWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowFormationWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowFormationWidth) = value;
		}
	}

	public unsafe float FollowFormationLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowFormationLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowFormationLength) = value;
		}
	}

	public unsafe float FollowFormationHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowFormationHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowFormationHeight) = value;
		}
	}

	public unsafe float FollowFormationDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowFormationDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowFormationDistance) = value;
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

	public unsafe float FollowStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowStrength) = value;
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

	public unsafe bool bStopFollowingWhenTooFar
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStopFollowingWhenTooFar);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStopFollowingWhenTooFar) = value;
		}
	}

	public unsafe float MaxFollowDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFollowDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFollowDistance) = value;
		}
	}

	public unsafe float FollowDistanceGraceTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowDistanceGraceTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowDistanceGraceTime) = value;
		}
	}

	public unsafe float FollowArrivalSoftness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowArrivalSoftness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowArrivalSoftness) = value;
		}
	}

	public unsafe FVector FollowOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_FollowOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_FollowOffset) = value;
		}
	}

	public unsafe bool bFollowOffsetInTargetSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFollowOffsetInTargetSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFollowOffsetInTargetSpace) = value;
		}
	}

	public unsafe float RejoinDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RejoinDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RejoinDistance) = value;
		}
	}

	public unsafe bool bAutoRejoinTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoRejoinTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoRejoinTarget) = value;
		}
	}

	public unsafe float OrbitSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitSpeed) = value;
		}
	}

	public unsafe float OrbitCaptureStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitCaptureStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitCaptureStrength) = value;
		}
	}

	public unsafe float OrbitDirection
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitDirection);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitDirection) = value;
		}
	}

	public unsafe float OrbitTrackWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitTrackWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitTrackWidth) = value;
		}
	}

	public unsafe float OrbitTrackHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitTrackHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitTrackHeight) = value;
		}
	}

	public unsafe float OrbitOpenFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitOpenFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitOpenFadeDistance) = value;
		}
	}

	public unsafe bool bOrbitFillPath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOrbitFillPath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOrbitFillPath) = value;
		}
	}

	public unsafe float OrbitSpacingJitter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitSpacingJitter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitSpacingJitter) = value;
		}
	}

	public unsafe float OrbitSpacingStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitSpacingStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitSpacingStrength) = value;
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

	public TArray<FKuroNiagaraFishEffectChannel> EffectChannels
	{
		get
		{
			FastCheckIsValid();
			return _EffectChannels ?? (_EffectChannels = new TArray<FKuroNiagaraFishEffectChannel>(NativePtr + __PropertyOffset_EffectChannels, this));
		}
		set
		{
			EffectChannels.CopyAssign(value);
		}
	}

	public unsafe float SimulationRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SimulationRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SimulationRate) = value;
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNiagaraFishSchoolPreset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNiagaraFishSchoolPreset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroNiagaraFishSchoolPreset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset");
	}

	protected UKuroNiagaraFishSchoolPreset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
