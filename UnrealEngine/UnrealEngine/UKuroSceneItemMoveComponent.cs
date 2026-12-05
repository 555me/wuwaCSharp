#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroSceneItemMoveComponent")]
[UnrealStructLayout(832, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 832)]
public class UKuroSceneItemMoveComponent : UMovementComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateSplineMoveDistanceByPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble NewPosition;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UpdateSplineMoveDistance_FunctionParams
	{
		[FieldOffset(0)]
		public float NewDistanceAloneSpline;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UpdateDynamicSpeedSplineMoveParams_FunctionParams
	{
		[FieldOffset(0)]
		public float CurrentSpeed;

		[FieldOffset(4)]
		public float Acceleration;

		[FieldOffset(8)]
		public float TargetSpeed;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwitchTrackTarget_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewTargetActor;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __StopRotate_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroSceneItemStopRotateMethod StopMethod;

		[FieldOffset(1)]
		public bool bBroadcastRotateStopCallback;

		[FieldOffset(2)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __StopAllMove_FunctionParams
	{
		[FieldOffset(0)]
		public bool bBroadcastStopCallback;

		[FieldOffset(1)]
		public bool bBroadcastIndexCallback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __StartTrackMove_FunctionParams
	{
		[FieldOffset(0)]
		public nint TargetActor;

		[FieldOffset(8)]
		public float MoveSpeed;

		[FieldOffset(12)]
		public FRotator InitRotatorOffset;

		[FieldOffset(24)]
		public float angleSpeed;

		[FieldOffset(28)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __StartRotate_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __StartMoveWithSplineAtDynamicSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public nint SplineComponent;

		[FieldOffset(8)]
		public int MaxMoveTimes;

		[FieldOffset(12)]
		public bool Cycle;

		[FieldOffset(13)]
		public bool KeepLookAt;

		[FieldOffset(16)]
		public float InitSpeed;

		[FieldOffset(20)]
		public float Acceleration;

		[FieldOffset(24)]
		public float TargetSpeed;

		[FieldOffset(28)]
		public float StartDis;

		[FieldOffset(32)]
		public float EndDis;

		[FieldOffset(36)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __StartMoveWithSplineAtConstantTime_FunctionParams
	{
		[FieldOffset(0)]
		public nint SplineComponent;

		[FieldOffset(8)]
		public bool Repeat;

		[FieldOffset(9)]
		public bool Cycle;

		[FieldOffset(10)]
		public bool KeepLookAt;

		[FieldOffset(12)]
		public float TimeSec;

		[FieldOffset(16)]
		public nint TimeDisCurve;

		[FieldOffset(24)]
		public float StartTimeOffset;

		[FieldOffset(28)]
		public float StartDis;

		[FieldOffset(32)]
		public float EndDis;

		[FieldOffset(36)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetTickingRotateEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnabled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetTickingMoveEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnabled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetMaxDeltaDegreePerSecondForUpdatingLookAt_FunctionParams
	{
		[FieldOffset(0)]
		public float MaxDegreePerSecond;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetGroupsToIgnoreMask_FunctionParams
	{
		[FieldOffset(0)]
		public byte GroupMask;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetGroupsToAvoidMask_FunctionParams
	{
		[FieldOffset(0)]
		public byte GroupMask;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnableDebugForMove_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetAvoidanceGroupMask_FunctionParams
	{
		[FieldOffset(0)]
		public byte GroupMask;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetAvoidanceEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __Kuro_SetGravityDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector InGravityDirect;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __Kuro_GetGravityDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsRotating_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __IsMoving_FunctionParams
	{
		[FieldOffset(0)]
		public bool ConsiderSimpleWaitAsMoving;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InitRotationData_FunctionParams
	{
		[FieldOffset(0)]
		public nint TargetActor;

		[FieldOffset(8)]
		public bool IsLoop;

		[FieldOffset(9)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetSplineRunState_FunctionParams
	{
		[FieldOffset(0)]
		public ESplineRunState __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetSimpleRunState_FunctionParams
	{
		[FieldOffset(0)]
		public ESimpleRunState __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __GetNextMoveTarget_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble NextTarget;

		[FieldOffset(24)]
		public FVectorDouble CurrentVelocity;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetDistanceAlongSpline_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __FindTimeByValueIn01Curve_FunctionParams
	{
		[FieldOffset(0)]
		public nint Curve;

		[FieldOffset(8)]
		public float TargetValue;

		[FieldOffset(12)]
		public float ResultTime;

		[FieldOffset(16)]
		public int MaxSearchDepth;

		[FieldOffset(20)]
		public float Tolerance;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __CalcVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddRotationStep_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator BeginRotation;

		[FieldOffset(12)]
		public FRotator EndRotation;

		[FieldOffset(24)]
		public float TimeSec;

		[FieldOffset(28)]
		public float CdSec;

		[FieldOffset(32)]
		public nint RotateCurve;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddMoveTarget_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble Loc;

		[FieldOffset(24)]
		public float MoveTime;

		[FieldOffset(28)]
		public float WaitTime;

		[FieldOffset(32)]
		public float MaxSpeed;

		[FieldOffset(36)]
		public float Acceleration;
	}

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

	private static nint __UpdateSplineMoveDistanceByPosition_NativeFunctionPtr;

	private static nint __UpdateSplineMoveDistance_NativeFunctionPtr;

	private static nint __UpdateDynamicSpeedSplineMoveParams_NativeFunctionPtr;

	private static nint __SwitchTrackTarget_NativeFunctionPtr;

	private static nint __StopRotate_NativeFunctionPtr;

	private static nint __StopAllMove_NativeFunctionPtr;

	private static nint __StartTrackMove_NativeFunctionPtr;

	private static nint __StartRotate_NativeFunctionPtr;

	private static nint __StartMoveWithSplineAtDynamicSpeed_NativeFunctionPtr;

	private static nint __StartMoveWithSplineAtConstantTime_NativeFunctionPtr;

	private static nint __SetTickingRotateEnable_NativeFunctionPtr;

	private static nint __SetTickingMoveEnable_NativeFunctionPtr;

	private static nint __SetMaxDeltaDegreePerSecondForUpdatingLookAt_NativeFunctionPtr;

	private static nint __SetGroupsToIgnoreMask_NativeFunctionPtr;

	private static nint __SetGroupsToAvoidMask_NativeFunctionPtr;

	private static nint __SetEnableDebugForMove_NativeFunctionPtr;

	private static nint __SetAvoidanceGroupMask_NativeFunctionPtr;

	private static nint __SetAvoidanceEnabled_NativeFunctionPtr;

	private static nint __Kuro_SetGravityDirect_NativeFunctionPtr;

	private static nint __Kuro_GetGravityDirect_NativeFunctionPtr;

	private static nint __IsRotating_NativeFunctionPtr;

	private static nint __IsMoving_NativeFunctionPtr;

	private static nint __InitRotationData_NativeFunctionPtr;

	private static nint __GetSplineRunState_NativeFunctionPtr;

	private static nint __GetSimpleRunState_NativeFunctionPtr;

	private static nint __GetNextMoveTarget_NativeFunctionPtr;

	private static nint __GetDistanceAlongSpline_NativeFunctionPtr;

	private static nint __FindTimeByValueIn01Curve_NativeFunctionPtr;

	private static nint __CalcVelocity_NativeFunctionPtr;

	private static nint __AddRotationStep_NativeFunctionPtr;

	private static nint __AddMoveTarget_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe bool UpdateSplineMoveDistanceByPosition(FVectorDouble NewPosition)
	{
		__UpdateSplineMoveDistanceByPosition_FunctionParams* ptr = (__UpdateSplineMoveDistanceByPosition_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateSplineMoveDistanceByPosition_NativeFunctionPtr, ptr);
		ptr->NewPosition = NewPosition;
		UnrealReflectionUtils.CallUFunction(NativePtr, __UpdateSplineMoveDistanceByPosition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool UpdateSplineMoveDistance(float NewDistanceAloneSpline)
	{
		__UpdateSplineMoveDistance_FunctionParams* ptr = (__UpdateSplineMoveDistance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateSplineMoveDistance_NativeFunctionPtr, ptr);
		ptr->NewDistanceAloneSpline = NewDistanceAloneSpline;
		UnrealReflectionUtils.CallUFunction(NativePtr, __UpdateSplineMoveDistance_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool UpdateDynamicSpeedSplineMoveParams(float CurrentSpeed, float Acceleration, float TargetSpeed)
	{
		__UpdateDynamicSpeedSplineMoveParams_FunctionParams* ptr = (__UpdateDynamicSpeedSplineMoveParams_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateDynamicSpeedSplineMoveParams_NativeFunctionPtr, ptr);
		ptr->CurrentSpeed = CurrentSpeed;
		ptr->Acceleration = Acceleration;
		ptr->TargetSpeed = TargetSpeed;
		UnrealReflectionUtils.CallUFunction(NativePtr, __UpdateDynamicSpeedSplineMoveParams_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SwitchTrackTarget(AActor? NewTargetActor)
	{
		__SwitchTrackTarget_FunctionParams* ptr = (__SwitchTrackTarget_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchTrackTarget_NativeFunctionPtr, ptr);
		ptr->NewTargetActor = NewTargetActor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchTrackTarget_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool StopRotate(EKuroSceneItemStopRotateMethod StopMethod, bool bBroadcastRotateStopCallback = false)
	{
		__StopRotate_FunctionParams* ptr = (__StopRotate_FunctionParams*)(((long)stackalloc byte[18] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StopRotate_NativeFunctionPtr, ptr);
		ptr->StopMethod = StopMethod;
		ptr->bBroadcastRotateStopCallback = bBroadcastRotateStopCallback;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopRotate_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void StopAllMove(bool bBroadcastStopCallback = false, bool bBroadcastIndexCallback = false)
	{
		__StopAllMove_FunctionParams* ptr = (__StopAllMove_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StopAllMove_NativeFunctionPtr, ptr);
		ptr->bBroadcastStopCallback = bBroadcastStopCallback;
		ptr->bBroadcastIndexCallback = bBroadcastIndexCallback;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopAllMove_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool StartTrackMove(AActor? TargetActor, float MoveSpeed, FRotator InitRotatorOffset, float angleSpeed)
	{
		__StartTrackMove_FunctionParams* ptr = (__StartTrackMove_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartTrackMove_NativeFunctionPtr, ptr);
		ptr->TargetActor = TargetActor?.NativePtr ?? IntPtr.Zero;
		ptr->MoveSpeed = MoveSpeed;
		ptr->InitRotatorOffset = InitRotatorOffset;
		ptr->angleSpeed = angleSpeed;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartTrackMove_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool StartRotate()
	{
		__StartRotate_FunctionParams* ptr = (__StartRotate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartRotate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartRotate_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool StartMoveWithSplineAtDynamicSpeed(USplineComponent? SplineComponent, int MaxMoveTimes, bool Cycle, bool KeepLookAt, float InitSpeed, float Acceleration, float TargetSpeed, float StartDis = -1f, float EndDis = -1f)
	{
		__StartMoveWithSplineAtDynamicSpeed_FunctionParams* ptr = (__StartMoveWithSplineAtDynamicSpeed_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartMoveWithSplineAtDynamicSpeed_NativeFunctionPtr, ptr);
		ptr->SplineComponent = SplineComponent?.NativePtr ?? IntPtr.Zero;
		ptr->MaxMoveTimes = MaxMoveTimes;
		ptr->Cycle = Cycle;
		ptr->KeepLookAt = KeepLookAt;
		ptr->InitSpeed = InitSpeed;
		ptr->Acceleration = Acceleration;
		ptr->TargetSpeed = TargetSpeed;
		ptr->StartDis = StartDis;
		ptr->EndDis = EndDis;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartMoveWithSplineAtDynamicSpeed_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool StartMoveWithSplineAtConstantTime(USplineComponent? SplineComponent, bool Repeat, bool Cycle, bool KeepLookAt, float TimeSec, UCurveFloat? TimeDisCurve, float StartTimeOffset, float StartDis = -1f, float EndDis = -1f)
	{
		__StartMoveWithSplineAtConstantTime_FunctionParams* ptr = (__StartMoveWithSplineAtConstantTime_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartMoveWithSplineAtConstantTime_NativeFunctionPtr, ptr);
		ptr->SplineComponent = SplineComponent?.NativePtr ?? IntPtr.Zero;
		ptr->Repeat = Repeat;
		ptr->Cycle = Cycle;
		ptr->KeepLookAt = KeepLookAt;
		ptr->TimeSec = TimeSec;
		ptr->TimeDisCurve = TimeDisCurve?.NativePtr ?? IntPtr.Zero;
		ptr->StartTimeOffset = StartTimeOffset;
		ptr->StartDis = StartDis;
		ptr->EndDis = EndDis;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartMoveWithSplineAtConstantTime_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void SetTickingRotateEnable(bool bEnabled)
	{
		__SetTickingRotateEnable_FunctionParams* ptr = (__SetTickingRotateEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTickingRotateEnable_NativeFunctionPtr, ptr);
		ptr->bEnabled = bEnabled;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTickingRotateEnable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetTickingMoveEnable(bool bEnabled)
	{
		__SetTickingMoveEnable_FunctionParams* ptr = (__SetTickingMoveEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTickingMoveEnable_NativeFunctionPtr, ptr);
		ptr->bEnabled = bEnabled;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTickingMoveEnable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetMaxDeltaDegreePerSecondForUpdatingLookAt(float MaxDegreePerSecond)
	{
		__SetMaxDeltaDegreePerSecondForUpdatingLookAt_FunctionParams* ptr = (__SetMaxDeltaDegreePerSecondForUpdatingLookAt_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetMaxDeltaDegreePerSecondForUpdatingLookAt_NativeFunctionPtr, ptr);
		ptr->MaxDegreePerSecond = MaxDegreePerSecond;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetMaxDeltaDegreePerSecondForUpdatingLookAt_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetGroupsToIgnoreMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToIgnoreMask_FunctionParams* ptr = (__SetGroupsToIgnoreMask_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGroupsToIgnoreMask_NativeFunctionPtr, ptr);
		if (GroupMask != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), (nint)(&ptr->GroupMask), GroupMask.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetGroupsToIgnoreMask_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetGroupsToAvoidMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToAvoidMask_FunctionParams* ptr = (__SetGroupsToAvoidMask_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGroupsToAvoidMask_NativeFunctionPtr, ptr);
		if (GroupMask != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), (nint)(&ptr->GroupMask), GroupMask.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetGroupsToAvoidMask_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnableDebugForMove(bool Enable)
	{
		__SetEnableDebugForMove_FunctionParams* ptr = (__SetEnableDebugForMove_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnableDebugForMove_NativeFunctionPtr, ptr);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnableDebugForMove_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetAvoidanceGroupMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetAvoidanceGroupMask_FunctionParams* ptr = (__SetAvoidanceGroupMask_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAvoidanceGroupMask_NativeFunctionPtr, ptr);
		if (GroupMask != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), (nint)(&ptr->GroupMask), GroupMask.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetAvoidanceGroupMask_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetAvoidanceEnabled(bool bEnable)
	{
		__SetAvoidanceEnabled_FunctionParams* ptr = (__SetAvoidanceEnabled_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAvoidanceEnabled_NativeFunctionPtr, ptr);
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetAvoidanceEnabled_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Kuro_SetGravityDirect(FVector InGravityDirect)
	{
		__Kuro_SetGravityDirect_FunctionParams* ptr = (__Kuro_SetGravityDirect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Kuro_SetGravityDirect_NativeFunctionPtr, ptr);
		ptr->InGravityDirect = InGravityDirect;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Kuro_SetGravityDirect_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe FVector Kuro_GetGravityDirect()
	{
		__Kuro_GetGravityDirect_FunctionParams* ptr = (__Kuro_GetGravityDirect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Kuro_GetGravityDirect_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __Kuro_GetGravityDirect_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsRotating()
	{
		__IsRotating_FunctionParams* ptr = (__IsRotating_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsRotating_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsRotating_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsMoving(bool ConsiderSimpleWaitAsMoving = false)
	{
		__IsMoving_FunctionParams* ptr = (__IsMoving_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsMoving_NativeFunctionPtr, ptr);
		ptr->ConsiderSimpleWaitAsMoving = ConsiderSimpleWaitAsMoving;
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsMoving_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool InitRotationData(AActor? TargetActor, bool IsLoop)
	{
		__InitRotationData_FunctionParams* ptr = (__InitRotationData_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitRotationData_NativeFunctionPtr, ptr);
		ptr->TargetActor = TargetActor?.NativePtr ?? IntPtr.Zero;
		ptr->IsLoop = IsLoop;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InitRotationData_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe ESplineRunState GetSplineRunState()
	{
		__GetSplineRunState_FunctionParams* ptr = (__GetSplineRunState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSplineRunState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSplineRunState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe ESimpleRunState GetSimpleRunState()
	{
		__GetSimpleRunState_FunctionParams* ptr = (__GetSimpleRunState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleRunState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleRunState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetNextMoveTarget(ref FVectorDouble NextTarget, ref FVectorDouble CurrentVelocity)
	{
		__GetNextMoveTarget_FunctionParams* ptr = (__GetNextMoveTarget_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNextMoveTarget_NativeFunctionPtr, ptr);
		ptr->NextTarget = NextTarget;
		ptr->CurrentVelocity = CurrentVelocity;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNextMoveTarget_NativeFunctionPtr, ptr);
		NextTarget = ptr->NextTarget;
		CurrentVelocity = ptr->CurrentVelocity;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetDistanceAlongSpline()
	{
		__GetDistanceAlongSpline_FunctionParams* ptr = (__GetDistanceAlongSpline_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDistanceAlongSpline_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetDistanceAlongSpline_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool FindTimeByValueIn01Curve(UCurveFloat? Curve, float TargetValue, ref float ResultTime, int MaxSearchDepth = 100, float Tolerance = 1E-06f)
	{
		__FindTimeByValueIn01Curve_FunctionParams* ptr = (__FindTimeByValueIn01Curve_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__FindTimeByValueIn01Curve_NativeFunctionPtr, ptr);
		ptr->Curve = Curve?.NativePtr ?? IntPtr.Zero;
		ptr->TargetValue = TargetValue;
		ptr->ResultTime = ResultTime;
		ptr->MaxSearchDepth = MaxSearchDepth;
		ptr->Tolerance = Tolerance;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __FindTimeByValueIn01Curve_NativeFunctionPtr, ptr);
		ResultTime = ptr->ResultTime;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void CalcVelocity(float DeltaTime)
	{
		__CalcVelocity_FunctionParams* ptr = (__CalcVelocity_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CalcVelocity_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(NativePtr, __CalcVelocity_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool AddRotationStep(in FRotator BeginRotation, in FRotator EndRotation, float TimeSec, float CdSec, UCurveFloat? RotateCurve = null)
	{
		__AddRotationStep_FunctionParams* ptr = (__AddRotationStep_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddRotationStep_NativeFunctionPtr, ptr);
		ptr->BeginRotation = BeginRotation;
		ptr->EndRotation = EndRotation;
		ptr->TimeSec = TimeSec;
		ptr->CdSec = CdSec;
		ptr->RotateCurve = RotateCurve?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddRotationStep_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void AddMoveTarget(FVectorDouble Loc, float MoveTime, float WaitTime, float MaxSpeed = -1f, float Acceleration = -1f)
	{
		__AddMoveTarget_FunctionParams* ptr = (__AddMoveTarget_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddMoveTarget_NativeFunctionPtr, ptr);
		ptr->Loc = Loc;
		ptr->MoveTime = MoveTime;
		ptr->WaitTime = WaitTime;
		ptr->MaxSpeed = MaxSpeed;
		ptr->Acceleration = Acceleration;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddMoveTarget_NativeFunctionPtr, ptr);
	}

	static UKuroSceneItemMoveComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroSceneItemMoveComponent");
	}

	protected UKuroSceneItemMoveComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
