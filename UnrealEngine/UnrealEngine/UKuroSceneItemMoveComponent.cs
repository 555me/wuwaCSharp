#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroSceneItemMoveComponent")]
[UnrealStructLayout(848, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 848)]
public class UKuroSceneItemMoveComponent : UMovementComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroSceneItemMoveComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CustomTimeDilation;

	internal static int __PropertyOffset_bUseRVOAvoidance;

	internal static byte __PropertyMask_bUseRVOAvoidance;

	internal static int __PropertyOffset_AvoidanceUID;

	internal static int __PropertyOffset_AvoidanceGroup;

	private FNavAvoidanceMask? _AvoidanceGroup;

	internal static int __PropertyOffset_GroupsToAvoid;

	private FNavAvoidanceMask? _GroupsToAvoid;

	internal static int __PropertyOffset_GroupsToIgnore;

	private FNavAvoidanceMask? _GroupsToIgnore;

	internal static int __PropertyOffset_AvoidanceWeight;

	internal static int __PropertyOffset_AvoidanceHeight;

	internal static int __PropertyOffset_AvoidanceRadius;

	internal static int __PropertyOffset_AvoidanceConsiderationRadius;

	internal static int __PropertyOffset_bWasAvoidanceUpdated;

	internal static byte __PropertyMask_bWasAvoidanceUpdated;

	internal static int __PropertyOffset_SplineMoveData;

	private FSplineMoveData? _SplineMoveData;

	internal static int __PropertyOffset_OnStopCallback;

	private FOnStopEvent? _OnStopCallback;

	internal static int __PropertyOffset_OnMoveStopCallback;

	private FOnStopEvent? _OnMoveStopCallback;

	internal static int __PropertyOffset_OnArrivePointCallback;

	private FOnArrivePoint? _OnArrivePointCallback;

	internal static int __PropertyOffset_OnRotateStopCallback;

	private FOnStopEvent? _OnRotateStopCallback;

	public unsafe float CustomTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomTimeDilation) = value;
		}
	}

	public unsafe bool bUseRVOAvoidance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseRVOAvoidance) & __PropertyMask_bUseRVOAvoidance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseRVOAvoidance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseRVOAvoidance) & ~__PropertyMask_bUseRVOAvoidance) | (value ? __PropertyMask_bUseRVOAvoidance : 0));
		}
	}

	public unsafe int AvoidanceUID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AvoidanceUID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AvoidanceUID) = value;
		}
	}

	public FNavAvoidanceMask AvoidanceGroup
	{
		get
		{
			FastCheckIsValid();
			return _AvoidanceGroup ?? (_AvoidanceGroup = new FNavAvoidanceMask(NativePtr + __PropertyOffset_AvoidanceGroup, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_AvoidanceGroup, value.NativePtr);
		}
	}

	public FNavAvoidanceMask GroupsToAvoid
	{
		get
		{
			FastCheckIsValid();
			return _GroupsToAvoid ?? (_GroupsToAvoid = new FNavAvoidanceMask(NativePtr + __PropertyOffset_GroupsToAvoid, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_GroupsToAvoid, value.NativePtr);
		}
	}

	public FNavAvoidanceMask GroupsToIgnore
	{
		get
		{
			FastCheckIsValid();
			return _GroupsToIgnore ?? (_GroupsToIgnore = new FNavAvoidanceMask(NativePtr + __PropertyOffset_GroupsToIgnore, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_GroupsToIgnore, value.NativePtr);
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

	public unsafe float AvoidanceHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceHeight) = value;
		}
	}

	public unsafe float AvoidanceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceRadius) = value;
		}
	}

	public unsafe float AvoidanceConsiderationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceConsiderationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceConsiderationRadius) = value;
		}
	}

	public unsafe bool bWasAvoidanceUpdated
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWasAvoidanceUpdated) & __PropertyMask_bWasAvoidanceUpdated) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWasAvoidanceUpdated) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWasAvoidanceUpdated) & ~__PropertyMask_bWasAvoidanceUpdated) | (value ? __PropertyMask_bWasAvoidanceUpdated : 0));
		}
	}

	public FSplineMoveData SplineMoveData
	{
		get
		{
			FastCheckIsValid();
			return _SplineMoveData ?? (_SplineMoveData = new FSplineMoveData(NativePtr + __PropertyOffset_SplineMoveData, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSplineMoveData.StaticStruct(), NativePtr + __PropertyOffset_SplineMoveData, value.NativePtr);
		}
	}

	public FOnStopEvent OnStopCallback
	{
		get
		{
			FastCheckIsValid();
			return _OnStopCallback ?? (_OnStopCallback = new FOnStopEvent(NativePtr + __PropertyOffset_OnStopCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStopCallback, value?.NativePtr ?? 0);
		}
	}

	public FOnStopEvent OnMoveStopCallback
	{
		get
		{
			FastCheckIsValid();
			return _OnMoveStopCallback ?? (_OnMoveStopCallback = new FOnStopEvent(NativePtr + __PropertyOffset_OnMoveStopCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMoveStopCallback, value?.NativePtr ?? 0);
		}
	}

	public FOnArrivePoint OnArrivePointCallback
	{
		get
		{
			FastCheckIsValid();
			return _OnArrivePointCallback ?? (_OnArrivePointCallback = new FOnArrivePoint(NativePtr + __PropertyOffset_OnArrivePointCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnArrivePointCallback, value?.NativePtr ?? 0);
		}
	}

	public FOnStopEvent OnRotateStopCallback
	{
		get
		{
			FastCheckIsValid();
			return _OnRotateStopCallback ?? (_OnRotateStopCallback = new FOnStopEvent(NativePtr + __PropertyOffset_OnRotateStopCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRotateStopCallback, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneItemMoveComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneItemMoveComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool UpdateSplineMoveDistanceByPosition(FVectorDouble NewPosition)
	{
		return __UpdateSplineMoveDistanceByPosition_Internal(NativePtr, NewPosition);
	}

	public bool UpdateSplineMoveDistance(float NewDistanceAloneSpline)
	{
		return __UpdateSplineMoveDistance_Internal(NativePtr, NewDistanceAloneSpline);
	}

	public bool UpdateDynamicSpeedSplineMoveParams(float CurrentSpeed, float Acceleration, float TargetSpeed)
	{
		return __UpdateDynamicSpeedSplineMoveParams_Internal(NativePtr, CurrentSpeed, Acceleration, TargetSpeed);
	}

	public bool SwitchTrackTarget(AActor? NewTargetActor)
	{
		return __SwitchTrackTarget_Internal(NativePtr, NewTargetActor?.NativePtr ?? IntPtr.Zero);
	}

	public bool StopRotate(EKuroSceneItemStopRotateMethod StopMethod, bool bBroadcastRotateStopCallback = false)
	{
		return __StopRotate_Internal(NativePtr, StopMethod, bBroadcastRotateStopCallback);
	}

	public void StopAllMove(bool bBroadcastStopCallback = false, bool bBroadcastIndexCallback = false)
	{
		__StopAllMove_Internal(NativePtr, bBroadcastStopCallback, bBroadcastIndexCallback);
	}

	public bool StartTrackMove(AActor? TargetActor, float MoveSpeed, FRotator InitRotatorOffset, float angleSpeed)
	{
		return __StartTrackMove_Internal(NativePtr, TargetActor?.NativePtr ?? IntPtr.Zero, MoveSpeed, InitRotatorOffset, angleSpeed);
	}

	public bool StartRotate()
	{
		return __StartRotate_Internal(NativePtr);
	}

	public bool StartMoveWithSplineAtDynamicSpeed(USplineComponent? SplineComponent, int MaxMoveTimes, bool Cycle, bool KeepLookAt, float InitSpeed, float Acceleration, float TargetSpeed, float StartDis = -1f, float EndDis = -1f, bool EnableSplineMoveSmoothing = false, float ObjectLength = 0f)
	{
		return __StartMoveWithSplineAtDynamicSpeed_Internal(NativePtr, SplineComponent?.NativePtr ?? IntPtr.Zero, MaxMoveTimes, Cycle, KeepLookAt, InitSpeed, Acceleration, TargetSpeed, StartDis, EndDis, EnableSplineMoveSmoothing, ObjectLength);
	}

	public bool StartMoveWithSplineAtConstantTime(USplineComponent? SplineComponent, bool Repeat, bool Cycle, bool KeepLookAt, float TimeSec, UCurveFloat? TimeDisCurve, float StartTimeOffset, float StartDis = -1f, float EndDis = -1f, bool EnableSplineMoveSmoothing = false, float ObjectLength = 0f)
	{
		return __StartMoveWithSplineAtConstantTime_Internal(NativePtr, SplineComponent?.NativePtr ?? IntPtr.Zero, Repeat, Cycle, KeepLookAt, TimeSec, TimeDisCurve?.NativePtr ?? IntPtr.Zero, StartTimeOffset, StartDis, EndDis, EnableSplineMoveSmoothing, ObjectLength);
	}

	public void SetTickingRotateEnable(bool bEnabled)
	{
		__SetTickingRotateEnable_Internal(NativePtr, bEnabled);
	}

	public void SetTickingMoveEnable(bool bEnabled)
	{
		__SetTickingMoveEnable_Internal(NativePtr, bEnabled);
	}

	public void SetMaxDeltaDegreePerSecondForUpdatingLookAt(float MaxDegreePerSecond)
	{
		__SetMaxDeltaDegreePerSecondForUpdatingLookAt_Internal(NativePtr, MaxDegreePerSecond);
	}

	public void SetGroupsToIgnoreMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToIgnoreMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetGroupsToAvoidMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToAvoidMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetEnableDebugForMove(bool Enable)
	{
		__SetEnableDebugForMove_Internal(NativePtr, Enable);
	}

	public void SetAvoidanceGroupMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetAvoidanceGroupMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetAvoidanceEnabled(bool bEnable)
	{
		__SetAvoidanceEnabled_Internal(NativePtr, bEnable);
	}

	public void Kuro_SetGravityDirect(FVector InGravityDirect)
	{
		__Kuro_SetGravityDirect_Internal(NativePtr, InGravityDirect);
	}

	public FVector Kuro_GetGravityDirect()
	{
		return __Kuro_GetGravityDirect_Internal(NativePtr);
	}

	public bool IsRotating()
	{
		return __IsRotating_Internal(NativePtr);
	}

	public bool IsMoving(bool ConsiderSimpleWaitAsMoving = false)
	{
		return __IsMoving_Internal(NativePtr, ConsiderSimpleWaitAsMoving);
	}

	public bool InitRotationData(AActor? TargetActor, bool IsLoop)
	{
		return __InitRotationData_Internal(NativePtr, TargetActor?.NativePtr ?? IntPtr.Zero, IsLoop);
	}

	public ESplineRunState GetSplineRunState()
	{
		return __GetSplineRunState_Internal(NativePtr);
	}

	public ESimpleRunState GetSimpleRunState()
	{
		return __GetSimpleRunState_Internal(NativePtr);
	}

	public unsafe bool GetNextMoveTarget(ref FVectorDouble NextTarget, ref FVectorDouble CurrentVelocity)
	{
		fixed (FVectorDouble* ptr = &NextTarget)
		{
			void* ptr2 = ptr;
			fixed (FVectorDouble* ptr3 = &CurrentVelocity)
			{
				void* ptr4 = ptr3;
				return __GetNextMoveTarget_Internal(NativePtr, ref NextTarget, ref CurrentVelocity);
			}
		}
	}

	public float GetDistanceAlongSpline()
	{
		return __GetDistanceAlongSpline_Internal(NativePtr);
	}

	public unsafe static bool FindTimeByValueIn01Curve(UCurveFloat? Curve, float TargetValue, ref float ResultTime, int MaxSearchDepth = 100, float Tolerance = 1E-06f)
	{
		fixed (float* ptr = &ResultTime)
		{
			void* ptr2 = ptr;
			return __FindTimeByValueIn01Curve_Internal(Curve?.NativePtr ?? IntPtr.Zero, TargetValue, ref ResultTime, MaxSearchDepth, Tolerance);
		}
	}

	public void CalcVelocity(float DeltaTime)
	{
		__CalcVelocity_Internal(NativePtr, DeltaTime);
	}

	public bool AddRotationStep(in FRotator BeginRotation, in FRotator EndRotation, float TimeSec, float CdSec, UCurveFloat? RotateCurve = null)
	{
		return __AddRotationStep_Internal(NativePtr, in BeginRotation, in EndRotation, TimeSec, CdSec, RotateCurve?.NativePtr ?? IntPtr.Zero);
	}

	public void AddMoveTarget(FVectorDouble Loc, float MoveTime, float WaitTime, float MaxSpeed = -1f, float Acceleration = -1f)
	{
		__AddMoveTarget_Internal(NativePtr, Loc, MoveTime, WaitTime, MaxSpeed, Acceleration);
	}

	public unsafe bool AddFullAxisAngleRotationStep(in FQuat BeginRotation, in FVector RotationAxis, float RotationAngleDegrees, float TimeSec, float CdSec, UCurveFloat? RotateCurve = null)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = BeginRotation;
		return __AddFullAxisAngleRotationStep_Internal(NativePtr, in reference, in RotationAxis, RotationAngleDegrees, TimeSec, CdSec, RotateCurve?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateSplineMoveDistanceByPosition_Internal(nint @this, FVectorDouble NewPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateSplineMoveDistance_Internal(nint @this, float NewDistanceAloneSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateDynamicSpeedSplineMoveParams_Internal(nint @this, float CurrentSpeed, float Acceleration, float TargetSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SwitchTrackTarget_Internal(nint @this, nint NewTargetActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StopRotate_Internal(nint @this, EKuroSceneItemStopRotateMethod StopMethod, bool bBroadcastRotateStopCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllMove_Internal(nint @this, bool bBroadcastStopCallback, bool bBroadcastIndexCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartTrackMove_Internal(nint @this, nint TargetActor, float MoveSpeed, FRotator InitRotatorOffset, float angleSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartRotate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartMoveWithSplineAtDynamicSpeed_Internal(nint @this, nint SplineComponent, int MaxMoveTimes, bool Cycle, bool KeepLookAt, float InitSpeed, float Acceleration, float TargetSpeed, float StartDis, float EndDis, bool EnableSplineMoveSmoothing, float ObjectLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartMoveWithSplineAtConstantTime_Internal(nint @this, nint SplineComponent, bool Repeat, bool Cycle, bool KeepLookAt, float TimeSec, nint TimeDisCurve, float StartTimeOffset, float StartDis, float EndDis, bool EnableSplineMoveSmoothing, float ObjectLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickingRotateEnable_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickingMoveEnable_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxDeltaDegreePerSecondForUpdatingLookAt_Internal(nint @this, float MaxDegreePerSecond);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToIgnoreMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToAvoidMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableDebugForMove_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAvoidanceGroupMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAvoidanceEnabled_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_SetGravityDirect_Internal(nint @this, FVector InGravityDirect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetGravityDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRotating_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMoving_Internal(nint @this, bool ConsiderSimpleWaitAsMoving);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitRotationData_Internal(nint @this, nint TargetActor, bool IsLoop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern ESplineRunState __GetSplineRunState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern ESimpleRunState __GetSimpleRunState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetNextMoveTarget_Internal(nint @this, ref FVectorDouble NextTarget, ref FVectorDouble CurrentVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceAlongSpline_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FindTimeByValueIn01Curve_Internal(nint Curve, float TargetValue, ref float ResultTime, int MaxSearchDepth, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalcVelocity_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddRotationStep_Internal(nint @this, in FRotator BeginRotation, in FRotator EndRotation, float TimeSec, float CdSec, nint RotateCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddMoveTarget_Internal(nint @this, FVectorDouble Loc, float MoveTime, float WaitTime, float MaxSpeed, float Acceleration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddFullAxisAngleRotationStep_Internal(nint @this, in FQuat BeginRotation, in FVector RotationAxis, float RotationAngleDegrees, float TimeSec, float CdSec, nint RotateCurve);

	static UKuroSceneItemMoveComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroSceneItemMoveComponent");
	}

	protected UKuroSceneItemMoveComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
