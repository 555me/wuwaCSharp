#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool")]
[UnrealStructLayout(3536, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3536)]
public class AKuroNiagaraFishSchool : AKuroNiagaraFishSimulation, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SchoolId;

	internal static int __PropertyOffset_Preset;

	internal static int __PropertyOffset_bEnableFollowRangeLimit;

	internal static int __PropertyOffset_FollowRangeRadius;

	internal static int __PropertyOffset_FishSystemOverride;

	internal static int __PropertyOffset_bOverrideDistanceLOD;

	internal static int __PropertyOffset_DistanceLODOverride;

	private FKuroNiagaraFishDistanceLODSettings? _DistanceLODOverride;

	internal static int __PropertyOffset_NearSimulationRateOverride;

	internal static int __PropertyOffset_FishCount;

	internal static int __PropertyOffset_AppearanceOverrides;

	private FKuroNiagaraFishAppearanceOverrides? _AppearanceOverrides;

	internal static int __PropertyOffset_SwimOverrides;

	private FKuroNiagaraFishSwimOverrides? _SwimOverrides;

	internal static int __PropertyOffset_IdleOverrides;

	private FKuroNiagaraFishIdleOverrides? _IdleOverrides;

	internal static int __PropertyOffset_FollowOverrides;

	private FKuroNiagaraFishFollowOverrides? _FollowOverrides;

	internal static int __PropertyOffset_OrbitOverrides;

	private FKuroNiagaraFishOrbitOverrides? _OrbitOverrides;

	internal static int __PropertyOffset_InitialBehavior;

	internal static int __PropertyOffset_FollowTarget;

	internal static int __PropertyOffset_bFollowPlayerIfNoTarget;

	internal static int __PropertyOffset_OrbitSplineActor;

	internal static int __PropertyOffset_bEnableFlee;

	internal static int __PropertyOffset_FleeTarget;

	internal static int __PropertyOffset_FleeRadius;

	internal static int __PropertyOffset_FollowOffset;

	internal static int __PropertyOffset_bFollowOffsetInTargetSpace;

	internal static int __PropertyOffset_RejoinDistance;

	internal static int __PropertyOffset_bOverrideIdleAvoidPlayer;

	internal static int __PropertyOffset_bIdleAvoidPlayerOverride;

	internal static int __PropertyOffset_bOverrideReactToPlayerAttacks;

	internal static int __PropertyOffset_bReactToPlayerAttacksOverride;

	internal static int __PropertyOffset_ActiveFollowActor;

	internal static int __PropertyOffset_bAutoFollowPlayer;

	internal static int __PropertyOffset_bWantFollow;

	internal static int __PropertyOffset_DissolveFrom;

	internal static int __PropertyOffset_DissolveTo;

	internal static int __PropertyOffset_DissolveDuration;

	internal static int __PropertyOffset_DissolveElapsed;

	internal static int __PropertyOffset_bDissolvePlaying;

	internal static int __PropertyOffset_FollowAnchor;

	internal static int __PropertyOffset_OnBehaviorChanged;

	private FKuroNiagaraFishSchoolBehaviorChanged? _OnBehaviorChanged;

	internal static int __PropertyOffset_InitialSchoolBehavior;

	internal static int __PropertyOffset_bInitialSchoolBehaviorApplied;

	internal static int __PropertyOffset_DefaultSchoolFollowTarget;

	internal static int __PropertyOffset_DefaultSchoolOrbitActor;

	internal static int __PropertyOffset_bSchoolFollowPlayerIfNoTarget;

	internal static int __PropertyOffset_SchoolFollowOffset;

	internal static int __PropertyOffset_bSchoolFollowOffsetInTargetSpace;

	internal static int __PropertyOffset_SchoolRejoinDistance;

	internal static int __PropertyOffset_bAutoRejoinTarget;

	internal static int __PropertyOffset_bStopFollowingWhenTooFar;

	internal static int __PropertyOffset_MaxFollowDistance;

	internal static int __PropertyOffset_FollowDistanceGraceTime;

	internal static int __PropertyOffset_FollowTargetDistance;

	internal static int __PropertyOffset_IdleArea;

	internal static int __PropertyOffset_SchoolRenderer;

	internal static int __PropertyOffset_InteractionSource;

	internal static int __PropertyOffset_OnFollowChanged;

	private FKuroNiagaraFishSchoolFollowChanged? _OnFollowChanged;

	internal static int __PropertyOffset_FixedFollowPoint;

	internal static int __PropertyOffset_ResolvedPreset;

	internal static int __PropertyOffset_LegacyIdleOverrides;

	private FKuroNiagaraFishIdleOverrides? _LegacyIdleOverrides;

	internal static int __PropertyOffset_LegacyFollowOverrides;

	private FKuroNiagaraFishFollowOverrides? _LegacyFollowOverrides;

	internal static int __PropertyOffset_DefaultSchoolOrbitPath;

	internal static int __PropertyOffset_RuntimeAppearanceOverrides;

	private FKuroNiagaraFishAppearanceOverrides? _RuntimeAppearanceOverrides;

	internal static int __PropertyOffset_RuntimeSwimOverrides;

	private FKuroNiagaraFishSwimOverrides? _RuntimeSwimOverrides;

	internal static int __PropertyOffset_LastResolvedSwim;

	private FKuroNiagaraFishSwimOverrides? _LastResolvedSwim;

	internal static int __PropertyOffset_RuntimeIdleOverrides;

	private FKuroNiagaraFishIdleOverrides? _RuntimeIdleOverrides;

	internal static int __PropertyOffset_LastResolvedIdle;

	private FKuroNiagaraFishIdleOverrides? _LastResolvedIdle;

	internal static int __PropertyOffset_RuntimeFollowOverrides;

	private FKuroNiagaraFishFollowOverrides? _RuntimeFollowOverrides;

	internal static int __PropertyOffset_LastResolvedFollow;

	private FKuroNiagaraFishFollowOverrides? _LastResolvedFollow;

	internal static int __PropertyOffset_RuntimeOrbitOverrides;

	private FKuroNiagaraFishOrbitOverrides? _RuntimeOrbitOverrides;

	internal static int __PropertyOffset_LastResolvedOrbit;

	private FKuroNiagaraFishOrbitOverrides? _LastResolvedOrbit;

	public unsafe FName SchoolId
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SchoolId);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SchoolId) = value;
		}
	}

	public unsafe UKuroNiagaraFishSchoolPreset? Preset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroNiagaraFishSchoolPreset>((void**)(NativePtr + __PropertyOffset_Preset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Preset), value);
		}
	}

	public unsafe bool bEnableFollowRangeLimit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableFollowRangeLimit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableFollowRangeLimit) = value;
		}
	}

	public unsafe float FollowRangeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowRangeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowRangeRadius) = value;
		}
	}

	public unsafe UNiagaraSystem? FishSystemOverride
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_FishSystemOverride));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FishSystemOverride), value);
		}
	}

	public unsafe bool bOverrideDistanceLOD
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideDistanceLOD);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideDistanceLOD) = value;
		}
	}

	public FKuroNiagaraFishDistanceLODSettings DistanceLODOverride
	{
		get
		{
			FastCheckIsValid();
			return _DistanceLODOverride ?? (_DistanceLODOverride = new FKuroNiagaraFishDistanceLODSettings(NativePtr + __PropertyOffset_DistanceLODOverride, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishDistanceLODSettings.StaticStruct(), NativePtr + __PropertyOffset_DistanceLODOverride, value.NativePtr);
		}
	}

	public unsafe float NearSimulationRateOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NearSimulationRateOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NearSimulationRateOverride) = value;
		}
	}

	public unsafe int FishCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FishCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FishCount) = value;
		}
	}

	public FKuroNiagaraFishAppearanceOverrides AppearanceOverrides
	{
		get
		{
			FastCheckIsValid();
			return _AppearanceOverrides ?? (_AppearanceOverrides = new FKuroNiagaraFishAppearanceOverrides(NativePtr + __PropertyOffset_AppearanceOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishAppearanceOverrides.StaticStruct(), NativePtr + __PropertyOffset_AppearanceOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishSwimOverrides SwimOverrides
	{
		get
		{
			FastCheckIsValid();
			return _SwimOverrides ?? (_SwimOverrides = new FKuroNiagaraFishSwimOverrides(NativePtr + __PropertyOffset_SwimOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSwimOverrides.StaticStruct(), NativePtr + __PropertyOffset_SwimOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishIdleOverrides IdleOverrides
	{
		get
		{
			FastCheckIsValid();
			return _IdleOverrides ?? (_IdleOverrides = new FKuroNiagaraFishIdleOverrides(NativePtr + __PropertyOffset_IdleOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishIdleOverrides.StaticStruct(), NativePtr + __PropertyOffset_IdleOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishFollowOverrides FollowOverrides
	{
		get
		{
			FastCheckIsValid();
			return _FollowOverrides ?? (_FollowOverrides = new FKuroNiagaraFishFollowOverrides(NativePtr + __PropertyOffset_FollowOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishFollowOverrides.StaticStruct(), NativePtr + __PropertyOffset_FollowOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishOrbitOverrides OrbitOverrides
	{
		get
		{
			FastCheckIsValid();
			return _OrbitOverrides ?? (_OrbitOverrides = new FKuroNiagaraFishOrbitOverrides(NativePtr + __PropertyOffset_OrbitOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishOrbitOverrides.StaticStruct(), NativePtr + __PropertyOffset_OrbitOverrides, value.NativePtr);
		}
	}

	public unsafe byte InitialBehavior
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_InitialBehavior);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_InitialBehavior) = value;
		}
	}

	public unsafe AActor? FollowTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_FollowTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FollowTarget), value);
		}
	}

	public unsafe bool bFollowPlayerIfNoTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFollowPlayerIfNoTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFollowPlayerIfNoTarget) = value;
		}
	}

	public unsafe AActor? OrbitSplineActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_OrbitSplineActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OrbitSplineActor), value);
		}
	}

	public unsafe bool bEnableFlee
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableFlee);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableFlee) = value;
		}
	}

	public unsafe AActor? FleeTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_FleeTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FleeTarget), value);
		}
	}

	public unsafe float FleeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeRadius) = value;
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

	public unsafe bool bOverrideIdleAvoidPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideIdleAvoidPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideIdleAvoidPlayer) = value;
		}
	}

	public unsafe bool bIdleAvoidPlayerOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayerOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayerOverride) = value;
		}
	}

	public unsafe bool bOverrideReactToPlayerAttacks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideReactToPlayerAttacks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideReactToPlayerAttacks) = value;
		}
	}

	public unsafe bool bReactToPlayerAttacksOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacksOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacksOverride) = value;
		}
	}

	public unsafe AActor? ActiveFollowActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ActiveFollowActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ActiveFollowActor), value);
		}
	}

	public unsafe bool bAutoFollowPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoFollowPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoFollowPlayer) = value;
		}
	}

	public unsafe bool bWantFollow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWantFollow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWantFollow) = value;
		}
	}

	public unsafe float DissolveFrom
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DissolveFrom);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DissolveFrom) = value;
		}
	}

	public unsafe float DissolveTo
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DissolveTo);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DissolveTo) = value;
		}
	}

	public unsafe float DissolveDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DissolveDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DissolveDuration) = value;
		}
	}

	public unsafe float DissolveElapsed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DissolveElapsed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DissolveElapsed) = value;
		}
	}

	public unsafe bool bDissolvePlaying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDissolvePlaying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDissolvePlaying) = value;
		}
	}

	public unsafe USceneComponent? FollowAnchor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_FollowAnchor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FollowAnchor), value);
		}
	}

	public FKuroNiagaraFishSchoolBehaviorChanged OnBehaviorChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnBehaviorChanged ?? (_OnBehaviorChanged = new FKuroNiagaraFishSchoolBehaviorChanged(NativePtr + __PropertyOffset_OnBehaviorChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnBehaviorChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe int InitialSchoolBehavior
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_InitialSchoolBehavior);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_InitialSchoolBehavior) = value;
		}
	}

	public unsafe bool bInitialSchoolBehaviorApplied
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitialSchoolBehaviorApplied);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitialSchoolBehaviorApplied) = value;
		}
	}

	public unsafe AActor? DefaultSchoolFollowTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_DefaultSchoolFollowTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultSchoolFollowTarget), value);
		}
	}

	public unsafe AActor? DefaultSchoolOrbitActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_DefaultSchoolOrbitActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultSchoolOrbitActor), value);
		}
	}

	public unsafe bool bSchoolFollowPlayerIfNoTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSchoolFollowPlayerIfNoTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSchoolFollowPlayerIfNoTarget) = value;
		}
	}

	public unsafe FVector SchoolFollowOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SchoolFollowOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SchoolFollowOffset) = value;
		}
	}

	public unsafe bool bSchoolFollowOffsetInTargetSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSchoolFollowOffsetInTargetSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSchoolFollowOffsetInTargetSpace) = value;
		}
	}

	public unsafe float SchoolRejoinDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SchoolRejoinDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SchoolRejoinDistance) = value;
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

	public unsafe float FollowTargetDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FollowTargetDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FollowTargetDistance) = value;
		}
	}

	public unsafe UBoxComponent? IdleArea
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(NativePtr + __PropertyOffset_IdleArea));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_IdleArea), value);
		}
	}

	public unsafe UNiagaraComponent? SchoolRenderer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_SchoolRenderer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SchoolRenderer), value);
		}
	}

	public unsafe AActor? InteractionSource
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_InteractionSource));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_InteractionSource), value);
		}
	}

	public FKuroNiagaraFishSchoolFollowChanged OnFollowChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnFollowChanged ?? (_OnFollowChanged = new FKuroNiagaraFishSchoolFollowChanged(NativePtr + __PropertyOffset_OnFollowChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFollowChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe USceneComponent? FixedFollowPoint
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_FixedFollowPoint));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FixedFollowPoint), value);
		}
	}

	public unsafe UKuroNiagaraFishSchoolPreset? ResolvedPreset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroNiagaraFishSchoolPreset>((void**)(NativePtr + __PropertyOffset_ResolvedPreset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ResolvedPreset), value);
		}
	}

	public FKuroNiagaraFishIdleOverrides LegacyIdleOverrides
	{
		get
		{
			FastCheckIsValid();
			return _LegacyIdleOverrides ?? (_LegacyIdleOverrides = new FKuroNiagaraFishIdleOverrides(NativePtr + __PropertyOffset_LegacyIdleOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishIdleOverrides.StaticStruct(), NativePtr + __PropertyOffset_LegacyIdleOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishFollowOverrides LegacyFollowOverrides
	{
		get
		{
			FastCheckIsValid();
			return _LegacyFollowOverrides ?? (_LegacyFollowOverrides = new FKuroNiagaraFishFollowOverrides(NativePtr + __PropertyOffset_LegacyFollowOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishFollowOverrides.StaticStruct(), NativePtr + __PropertyOffset_LegacyFollowOverrides, value.NativePtr);
		}
	}

	public unsafe USplineComponent? DefaultSchoolOrbitPath
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_DefaultSchoolOrbitPath));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultSchoolOrbitPath), value);
		}
	}

	public FKuroNiagaraFishAppearanceOverrides RuntimeAppearanceOverrides
	{
		get
		{
			FastCheckIsValid();
			return _RuntimeAppearanceOverrides ?? (_RuntimeAppearanceOverrides = new FKuroNiagaraFishAppearanceOverrides(NativePtr + __PropertyOffset_RuntimeAppearanceOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishAppearanceOverrides.StaticStruct(), NativePtr + __PropertyOffset_RuntimeAppearanceOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishSwimOverrides RuntimeSwimOverrides
	{
		get
		{
			FastCheckIsValid();
			return _RuntimeSwimOverrides ?? (_RuntimeSwimOverrides = new FKuroNiagaraFishSwimOverrides(NativePtr + __PropertyOffset_RuntimeSwimOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSwimOverrides.StaticStruct(), NativePtr + __PropertyOffset_RuntimeSwimOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishSwimOverrides LastResolvedSwim
	{
		get
		{
			FastCheckIsValid();
			return _LastResolvedSwim ?? (_LastResolvedSwim = new FKuroNiagaraFishSwimOverrides(NativePtr + __PropertyOffset_LastResolvedSwim, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSwimOverrides.StaticStruct(), NativePtr + __PropertyOffset_LastResolvedSwim, value.NativePtr);
		}
	}

	public FKuroNiagaraFishIdleOverrides RuntimeIdleOverrides
	{
		get
		{
			FastCheckIsValid();
			return _RuntimeIdleOverrides ?? (_RuntimeIdleOverrides = new FKuroNiagaraFishIdleOverrides(NativePtr + __PropertyOffset_RuntimeIdleOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishIdleOverrides.StaticStruct(), NativePtr + __PropertyOffset_RuntimeIdleOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishIdleOverrides LastResolvedIdle
	{
		get
		{
			FastCheckIsValid();
			return _LastResolvedIdle ?? (_LastResolvedIdle = new FKuroNiagaraFishIdleOverrides(NativePtr + __PropertyOffset_LastResolvedIdle, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishIdleOverrides.StaticStruct(), NativePtr + __PropertyOffset_LastResolvedIdle, value.NativePtr);
		}
	}

	public FKuroNiagaraFishFollowOverrides RuntimeFollowOverrides
	{
		get
		{
			FastCheckIsValid();
			return _RuntimeFollowOverrides ?? (_RuntimeFollowOverrides = new FKuroNiagaraFishFollowOverrides(NativePtr + __PropertyOffset_RuntimeFollowOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishFollowOverrides.StaticStruct(), NativePtr + __PropertyOffset_RuntimeFollowOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishFollowOverrides LastResolvedFollow
	{
		get
		{
			FastCheckIsValid();
			return _LastResolvedFollow ?? (_LastResolvedFollow = new FKuroNiagaraFishFollowOverrides(NativePtr + __PropertyOffset_LastResolvedFollow, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishFollowOverrides.StaticStruct(), NativePtr + __PropertyOffset_LastResolvedFollow, value.NativePtr);
		}
	}

	public FKuroNiagaraFishOrbitOverrides RuntimeOrbitOverrides
	{
		get
		{
			FastCheckIsValid();
			return _RuntimeOrbitOverrides ?? (_RuntimeOrbitOverrides = new FKuroNiagaraFishOrbitOverrides(NativePtr + __PropertyOffset_RuntimeOrbitOverrides, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishOrbitOverrides.StaticStruct(), NativePtr + __PropertyOffset_RuntimeOrbitOverrides, value.NativePtr);
		}
	}

	public FKuroNiagaraFishOrbitOverrides LastResolvedOrbit
	{
		get
		{
			FastCheckIsValid();
			return _LastResolvedOrbit ?? (_LastResolvedOrbit = new FKuroNiagaraFishOrbitOverrides(NativePtr + __PropertyOffset_LastResolvedOrbit, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishOrbitOverrides.StaticStruct(), NativePtr + __PropertyOffset_LastResolvedOrbit, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroNiagaraFishSchool()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroNiagaraFishSchool(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateFollowAnchor()
	{
		__UpdateFollowAnchor_Internal(NativePtr);
	}

	public void UpdateDissolve(float DeltaSeconds)
	{
		__UpdateDissolve_Internal(NativePtr, DeltaSeconds);
	}

	public bool SwitchSchoolBehavior(int Behavior, AActor? Target, USplineComponent? Path)
	{
		return __SwitchSchoolBehavior_Internal(NativePtr, Behavior, Target?.NativePtr ?? IntPtr.Zero, Path?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void SwitchBehavior(int Behavior, AActor? Target, USplineComponent? Path, ref bool bSuccess)
	{
		fixed (bool* ptr = &bSuccess)
		{
			void* ptr2 = ptr;
			__SwitchBehavior_Internal(NativePtr, Behavior, Target?.NativePtr ?? IntPtr.Zero, Path?.NativePtr ?? IntPtr.Zero, ref bSuccess);
		}
	}

	public bool StartOrbit(USplineComponent? Path)
	{
		return __StartOrbit_Internal(NativePtr, Path?.NativePtr ?? IntPtr.Zero);
	}

	public bool StartFollowing(AActor? Target)
	{
		return __StartFollowing_Internal(NativePtr, Target?.NativePtr ?? IntPtr.Zero);
	}

	public void SetSwimSettings(in FKuroNiagaraFishSwimOverrides? Settings)
	{
		__SetSwimSettings_Internal(NativePtr, (Settings ?? new FKuroNiagaraFishSwimOverrides()).NativePtr);
	}

	public void SetStopFollowDistance(float Distance)
	{
		__SetStopFollowDistance_Internal(NativePtr, Distance);
	}

	public void SetSchoolStopFollowDistance(float Distance)
	{
		__SetSchoolStopFollowDistance_Internal(NativePtr, Distance);
	}

	public void SetSchoolOrbitDirection(bool bForward)
	{
		__SetSchoolOrbitDirection_Internal(NativePtr, bForward);
	}

	public void SetSchoolDissolve(float Progress)
	{
		__SetSchoolDissolve_Internal(NativePtr, Progress);
	}

	public bool SetPlayerAttackReactionEnabled(bool bEnabled)
	{
		return __SetPlayerAttackReactionEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetOrbitSettings(in FKuroNiagaraFishOrbitOverrides? Settings)
	{
		__SetOrbitSettings_Internal(NativePtr, (Settings ?? new FKuroNiagaraFishOrbitOverrides()).NativePtr);
	}

	public void SetOrbitDirection(bool bForward)
	{
		__SetOrbitDirection_Internal(NativePtr, bForward);
	}

	public void SetIdleSettings(in FKuroNiagaraFishIdleOverrides? Settings)
	{
		__SetIdleSettings_Internal(NativePtr, (Settings ?? new FKuroNiagaraFishIdleOverrides()).NativePtr);
	}

	public bool SetIdlePlayerAvoidanceEnabled(bool bEnabled)
	{
		return __SetIdlePlayerAvoidanceEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetIdleAreaLocation(FVector WorldLocation)
	{
		__SetIdleAreaLocation_Internal(NativePtr, WorldLocation);
	}

	public void SetIdleAreaExtent(FVector HalfExtent)
	{
		__SetIdleAreaExtent_Internal(NativePtr, HalfExtent);
	}

	public void SetFollowSettings(in FKuroNiagaraFishFollowOverrides? Settings)
	{
		__SetFollowSettings_Internal(NativePtr, (Settings ?? new FKuroNiagaraFishFollowOverrides()).NativePtr);
	}

	public void SetFishCount(int NewCount)
	{
		__SetFishCount_Internal(NativePtr, NewCount);
	}

	public void SetDissolve(float Progress)
	{
		__SetDissolve_Internal(NativePtr, Progress);
	}

	public void SetAppearanceSettings(in FKuroNiagaraFishAppearanceOverrides? Settings)
	{
		__SetAppearanceSettings_Internal(NativePtr, (Settings ?? new FKuroNiagaraFishAppearanceOverrides()).NativePtr);
	}

	public void ReturnToIdle()
	{
		__ReturnToIdle_Internal(NativePtr);
	}

	public void RefreshSchoolConfiguration()
	{
		__RefreshSchoolConfiguration_Internal(NativePtr);
	}

	public bool PrepareInitialParameters()
	{
		return __PrepareInitialParameters_Internal(NativePtr);
	}

	public void PlaySchoolDissolve(float Duration, bool bReverse)
	{
		__PlaySchoolDissolve_Internal(NativePtr, Duration, bReverse);
	}

	public void PlayDissolve(float Duration, bool bReverse)
	{
		__PlayDissolve_Internal(NativePtr, Duration, bReverse);
	}

	public void MaintainFollow()
	{
		__MaintainFollow_Internal(NativePtr);
	}

	public bool IsFollowing()
	{
		return __IsFollowing_Internal(NativePtr);
	}

	public void HandleFollowGameplayTagChanged(bool bFollowing)
	{
		__HandleFollowGameplayTagChanged_Internal(NativePtr, bFollowing);
	}

	public EKuroNiagaraFishSchoolBehavior GetSchoolBehavior()
	{
		return __GetSchoolBehavior_Internal(NativePtr);
	}

	public FVector GetIdleAreaLocation()
	{
		return __GetIdleAreaLocation_Internal(NativePtr);
	}

	public FVector GetIdleAreaExtent()
	{
		return __GetIdleAreaExtent_Internal(NativePtr);
	}

	public bool FollowFixedLocation(FVector WorldLocation)
	{
		return __FollowFixedLocation_Internal(NativePtr, WorldLocation);
	}

	public void ConfigureSchoolBehavior(int InInitialBehavior, AActor? InFollowTarget, AActor? OrbitActor, USplineComponent? DefaultPath, bool bFollowPlayer, FVector Offset, bool bTargetSpace, float InRejoinDistance)
	{
		__ConfigureSchoolBehavior_Internal(NativePtr, InInitialBehavior, InFollowTarget?.NativePtr ?? IntPtr.Zero, OrbitActor?.NativePtr ?? IntPtr.Zero, DefaultPath?.NativePtr ?? IntPtr.Zero, bFollowPlayer, Offset, bTargetSpace, InRejoinDistance);
	}

	public bool CompleteInitialParameters()
	{
		return __CompleteInitialParameters_Internal(NativePtr);
	}

	public void ClearSchoolRuntimeOverrides()
	{
		__ClearSchoolRuntimeOverrides_Internal(NativePtr);
	}

	public void ApplySchoolSettings()
	{
		__ApplySchoolSettings_Internal(NativePtr);
	}

	public void ApplySchoolFleeSettings(bool bEnabled, AActor? Target, float Radius)
	{
		__ApplySchoolFleeSettings_Internal(NativePtr, bEnabled, Target?.NativePtr ?? IntPtr.Zero, Radius);
	}

	public void ApplyFleeSettings()
	{
		__ApplyFleeSettings_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateFollowAnchor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateDissolve_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SwitchSchoolBehavior_Internal(nint @this, int Behavior, nint Target, nint Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchBehavior_Internal(nint @this, int Behavior, nint Target, nint Path, ref bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartOrbit_Internal(nint @this, nint Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartFollowing_Internal(nint @this, nint Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSwimSettings_Internal(nint @this, nint Settings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStopFollowDistance_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSchoolStopFollowDistance_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSchoolOrbitDirection_Internal(nint @this, bool bForward);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSchoolDissolve_Internal(nint @this, float Progress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetPlayerAttackReactionEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrbitSettings_Internal(nint @this, nint Settings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrbitDirection_Internal(nint @this, bool bForward);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIdleSettings_Internal(nint @this, nint Settings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetIdlePlayerAvoidanceEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIdleAreaLocation_Internal(nint @this, FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIdleAreaExtent_Internal(nint @this, FVector HalfExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFollowSettings_Internal(nint @this, nint Settings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFishCount_Internal(nint @this, int NewCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDissolve_Internal(nint @this, float Progress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAppearanceSettings_Internal(nint @this, nint Settings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReturnToIdle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshSchoolConfiguration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PrepareInitialParameters_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlaySchoolDissolve_Internal(nint @this, float Duration, bool bReverse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayDissolve_Internal(nint @this, float Duration, bool bReverse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MaintainFollow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFollowing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleFollowGameplayTagChanged_Internal(nint @this, bool bFollowing);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroNiagaraFishSchoolBehavior __GetSchoolBehavior_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetIdleAreaLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetIdleAreaExtent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FollowFixedLocation_Internal(nint @this, FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConfigureSchoolBehavior_Internal(nint @this, int InInitialBehavior, nint InFollowTarget, nint OrbitActor, nint DefaultPath, bool bFollowPlayer, FVector Offset, bool bTargetSpace, float InRejoinDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CompleteInitialParameters_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSchoolRuntimeOverrides_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySchoolSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySchoolFleeSettings_Internal(nint @this, bool bEnabled, nint Target, float Radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyFleeSettings_Internal(nint @this);

	static AKuroNiagaraFishSchool()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool");
	}

	protected AKuroNiagaraFishSchool(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
