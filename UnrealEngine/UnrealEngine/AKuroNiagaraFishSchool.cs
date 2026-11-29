#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool")]
[UnrealStructLayout(1808, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1808)]
public class AKuroNiagaraFishSchool : AKuroNiagaraFishSimulation, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SchoolId;

	internal static int __PropertyOffset_Preset;

	internal static int __PropertyOffset_FishSystemOverride;

	internal static int __PropertyOffset_SceneObstacleTag;

	internal static int __PropertyOffset_bOverrideDistanceLOD;

	internal static int __PropertyOffset_DistanceLODOverride;

	private FKuroNiagaraFishDistanceLODSettings? _DistanceLODOverride;

	internal static int __PropertyOffset_NearSimulationRateOverride;

	internal static int __PropertyOffset_FishCount;

	internal static int __PropertyOffset_bOverrideIdleAvoidPlayer;

	internal static int __PropertyOffset_bIdleAvoidPlayerOverride;

	internal static int __PropertyOffset_bOverrideReactToPlayerAttacks;

	internal static int __PropertyOffset_bReactToPlayerAttacksOverride;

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

	public unsafe FName SceneObstacleTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SceneObstacleTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SceneObstacleTag) = value;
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

	public bool StartOrbit(USplineComponent? Path)
	{
		return __StartOrbit_Internal(NativePtr, Path?.NativePtr ?? IntPtr.Zero);
	}

	public bool StartFollowing(AActor? Target)
	{
		return __StartFollowing_Internal(NativePtr, Target?.NativePtr ?? IntPtr.Zero);
	}

	public bool SetPlayerAttackReactionEnabled(bool bEnabled)
	{
		return __SetPlayerAttackReactionEnabled_Internal(NativePtr, bEnabled);
	}

	public bool SetIdlePlayerAvoidanceEnabled(bool bEnabled)
	{
		return __SetIdlePlayerAvoidanceEnabled_Internal(NativePtr, bEnabled);
	}

	public void ReturnToIdle()
	{
		__ReturnToIdle_Internal(NativePtr);
	}

	public void RefreshSchoolConfiguration()
	{
		__RefreshSchoolConfiguration_Internal(NativePtr);
	}

	public void RefreshSceneObstacles()
	{
		__RefreshSceneObstacles_Internal(NativePtr);
	}

	public bool IsFollowing()
	{
		return __IsFollowing_Internal(NativePtr);
	}

	public EKuroNiagaraFishSchoolBehavior GetSchoolBehavior()
	{
		return __GetSchoolBehavior_Internal(NativePtr);
	}

	public bool FollowFixedLocation(FVector WorldLocation)
	{
		return __FollowFixedLocation_Internal(NativePtr, WorldLocation);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartOrbit_Internal(nint @this, nint Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartFollowing_Internal(nint @this, nint Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetPlayerAttackReactionEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetIdlePlayerAvoidanceEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReturnToIdle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshSchoolConfiguration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshSceneObstacles_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFollowing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroNiagaraFishSchoolBehavior __GetSchoolBehavior_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FollowFixedLocation_Internal(nint @this, FVector WorldLocation);

	static AKuroNiagaraFishSchool()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchool");
	}

	protected AKuroNiagaraFishSchool(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
