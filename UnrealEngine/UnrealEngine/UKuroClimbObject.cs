using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroClimbObject")]
[UnrealStructLayout(544, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 544)]
public class UKuroClimbObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroClimbObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroClimbObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroClimbObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe TEnumAsByte<EClimbingArriveType> TryUpArrives(FVector InputDirect, float DebugDrawDuration, ref FTransform OutTrans)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTrans;
		TEnumAsByte<EClimbingArriveType> result = __TryUpArrives_Internal(NativePtr, InputDirect, DebugDrawDuration, ref reference);
		OutTrans = reference;
		return result;
	}

	public unsafe bool TryStartClimb(FTransform Trans, float DebugDrawDuration, ref FTransform OutTrans)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Trans;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = OutTrans;
		bool result = __TryStartClimb_Internal(NativePtr, in reference, DebugDrawDuration, ref reference2);
		OutTrans = reference2;
		return result;
	}

	public unsafe TEnumAsByte<ESprintVaultType> TrySprintVault(float DebugDrawDuration, ref FTransform OutTrans, ref float OutLongOffset)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTrans;
		fixed (float* ptr = &OutLongOffset)
		{
			void* ptr2 = ptr;
			TEnumAsByte<ESprintVaultType> result = __TrySprintVault_Internal(NativePtr, DebugDrawDuration, ref reference, ref OutLongOffset);
			OutTrans = reference;
			return result;
		}
	}

	public unsafe TEnumAsByte<EClimbingArriveType> TryClimbingArrives(FVector InputDirect, float DebugDrawDuration, ref FTransform OutTrans, bool NeedTryBlockUp = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTrans;
		TEnumAsByte<EClimbingArriveType> result = __TryClimbingArrives_Internal(NativePtr, InputDirect, DebugDrawDuration, ref reference, NeedTryBlockUp);
		OutTrans = reference;
		return result;
	}

	public void SyncFromOther(UKuroClimbObject? Other)
	{
		__SyncFromOther_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe bool ProcessClimbing(FVector MoveSpeed, float DeltaTime, bool IsTryMove, float DebugDrawDuration, ref FTransform OutTrans)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTrans;
		bool result = __ProcessClimbing_Internal(NativePtr, MoveSpeed, DeltaTime, IsTryMove, DebugDrawDuration, ref reference);
		OutTrans = reference;
		return result;
	}

	public bool NeedFollowHangOnStartingClimb()
	{
		return __NeedFollowHangOnStartingClimb_Internal(NativePtr);
	}

	public void InitUpArrives(TArray<FVector>? InUpArriveMoveOffsets, TArray<float>? InHeightMins, TArray<float>? InHeightMaxs)
	{
		__InitUpArrives_Internal(NativePtr, (InUpArriveMoveOffsets ?? new TArray<FVector>()).NativePtr, (InHeightMins ?? new TArray<float>()).NativePtr, (InHeightMaxs ?? new TArray<float>()).NativePtr);
	}

	public void InitSprintVault(float InForwardBlockHeight, float InForwardBlockRadius, float InForwardBlockDistanceMin, float InForwardBlockDistanceMax, FVector InSprintVaultMoveOffset, float InHeightMin, float InHeightMax, float InSprintVaultLongNeedDistance, float InSprintVaultLongHeight, ETraceTypeQuery InBlockChannel, float SprintVaultLongMin = 0f, float SprintVaultLongMax = 100f, float SprintVaultBlockMaxAngle = 45f)
	{
		__InitSprintVault_Internal(NativePtr, InForwardBlockHeight, InForwardBlockRadius, InForwardBlockDistanceMin, InForwardBlockDistanceMax, InSprintVaultMoveOffset, InHeightMin, InHeightMax, InSprintVaultLongNeedDistance, InSprintVaultLongHeight, InBlockChannel, SprintVaultLongMin, SprintVaultLongMax, SprintVaultBlockMaxAngle);
	}

	public void InitClimbSafety(float InRadius, float InHalfHeight, float InMaxOffset)
	{
		__InitClimbSafety_Internal(NativePtr, InRadius, InHalfHeight, InMaxOffset);
	}

	public void InitBlockUps(FVector InBlockUpOffset, float InBlockUpDetectRadius, float InBlockUpDetectDistance, float InBlockUpBackDistance, float InBlockUpBackMin = 50f, FVector? InBlockUpFinalMove = null, float BlockUpVerticalRangeMin = 0f, float BlockUpVerticalRangeMax = 200f)
	{
		__InitBlockUps_Internal(NativePtr, InBlockUpOffset, InBlockUpDetectRadius, InBlockUpDetectDistance, InBlockUpBackDistance, InBlockUpBackMin, InBlockUpFinalMove ?? new FVector(0f, 0f, 500f), BlockUpVerticalRangeMin, BlockUpVerticalRangeMax);
	}

	public void InitBase(UShapeComponent? InShapeComp, ECollisionChannel InClimbChannel, TArray<FVector>? BaseLocations, float InSphereRadius, float InActorToWallDist, float InDetectLength = 150f, float InSafetyHalfHeight = 0f, float InSafetyRadius = 0f)
	{
		__InitBase_Internal(NativePtr, InShapeComp?.NativePtr ?? IntPtr.Zero, InClimbChannel, (BaseLocations ?? new TArray<FVector>()).NativePtr, InSphereRadius, InActorToWallDist, InDetectLength, InSafetyHalfHeight, InSafetyRadius);
	}

	public FVector GetSecondMoveOffset()
	{
		return __GetSecondMoveOffset_Internal(NativePtr);
	}

	public FVector GetSafetyLocation()
	{
		return __GetSafetyLocation_Internal(NativePtr);
	}

	public void ExitClimb()
	{
		__ExitClimb_Internal(NativePtr);
	}

	public unsafe TEnumAsByte<EClimbingArriveType> D_TryUpArrives(FVectorDouble InputDirect, float DebugDrawDuration, ref FTransformDouble OutTrans)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = OutTrans;
		TEnumAsByte<EClimbingArriveType> result = __D_TryUpArrives_Internal(NativePtr, InputDirect, DebugDrawDuration, ref reference);
		OutTrans = reference;
		return result;
	}

	public unsafe bool D_TryStartClimb(FTransformDouble Trans, float DebugDrawDuration, ref FTransformDouble OutTrans)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Trans;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = OutTrans;
		bool result = __D_TryStartClimb_Internal(NativePtr, in reference, DebugDrawDuration, ref reference2);
		OutTrans = reference2;
		return result;
	}

	public unsafe TEnumAsByte<ESprintVaultType> D_TrySprintVault(float DebugDrawDuration, ref FTransformDouble OutTrans, ref float OutLongOffset)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = OutTrans;
		fixed (float* ptr = &OutLongOffset)
		{
			void* ptr2 = ptr;
			TEnumAsByte<ESprintVaultType> result = __D_TrySprintVault_Internal(NativePtr, DebugDrawDuration, ref reference, ref OutLongOffset);
			OutTrans = reference;
			return result;
		}
	}

	public unsafe TEnumAsByte<EClimbingArriveType> D_TryClimbingArrives(FVectorDouble InputDirect, float DebugDrawDuration, ref FTransformDouble OutTrans, bool NeedTryBlockUp = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = OutTrans;
		TEnumAsByte<EClimbingArriveType> result = __D_TryClimbingArrives_Internal(NativePtr, InputDirect, DebugDrawDuration, ref reference, NeedTryBlockUp);
		OutTrans = reference;
		return result;
	}

	public unsafe bool D_ProcessClimbing(FVectorDouble MoveSpeed, float DeltaTime, bool IsTryMove, float DebugDrawDuration, ref FTransformDouble OutTrans)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = OutTrans;
		bool result = __D_ProcessClimbing_Internal(NativePtr, MoveSpeed, DeltaTime, IsTryMove, DebugDrawDuration, ref reference);
		OutTrans = reference;
		return result;
	}

	public FVectorDouble D_GetSafetyLocation()
	{
		return __D_GetSafetyLocation_Internal(NativePtr);
	}

	public void ConfirmMove()
	{
		__ConfirmMove_Internal(NativePtr);
	}

	public bool ClimbBlock()
	{
		return __ClimbBlock_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EClimbingArriveType> __TryUpArrives_Internal(nint @this, FVector InputDirect, float DebugDrawDuration, ref FTransform OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryStartClimb_Internal(nint @this, in FTransform Trans, float DebugDrawDuration, ref FTransform OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ESprintVaultType> __TrySprintVault_Internal(nint @this, float DebugDrawDuration, ref FTransform OutTrans, ref float OutLongOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EClimbingArriveType> __TryClimbingArrives_Internal(nint @this, FVector InputDirect, float DebugDrawDuration, ref FTransform OutTrans, bool NeedTryBlockUp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SyncFromOther_Internal(nint @this, nint Other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProcessClimbing_Internal(nint @this, FVector MoveSpeed, float DeltaTime, bool IsTryMove, float DebugDrawDuration, ref FTransform OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NeedFollowHangOnStartingClimb_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitUpArrives_Internal(nint @this, nint InUpArriveMoveOffsets, nint InHeightMins, nint InHeightMaxs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitSprintVault_Internal(nint @this, float InForwardBlockHeight, float InForwardBlockRadius, float InForwardBlockDistanceMin, float InForwardBlockDistanceMax, FVector InSprintVaultMoveOffset, float InHeightMin, float InHeightMax, float InSprintVaultLongNeedDistance, float InSprintVaultLongHeight, TEnumAsByte<ETraceTypeQuery> InBlockChannel, float SprintVaultLongMin, float SprintVaultLongMax, float SprintVaultBlockMaxAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitClimbSafety_Internal(nint @this, float InRadius, float InHalfHeight, float InMaxOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitBlockUps_Internal(nint @this, FVector InBlockUpOffset, float InBlockUpDetectRadius, float InBlockUpDetectDistance, float InBlockUpBackDistance, float InBlockUpBackMin, FVector InBlockUpFinalMove, float BlockUpVerticalRangeMin, float BlockUpVerticalRangeMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitBase_Internal(nint @this, nint InShapeComp, TEnumAsByte<ECollisionChannel> InClimbChannel, nint BaseLocations, float InSphereRadius, float InActorToWallDist, float InDetectLength, float InSafetyHalfHeight, float InSafetyRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetSecondMoveOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetSafetyLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExitClimb_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EClimbingArriveType> __D_TryUpArrives_Internal(nint @this, FVectorDouble InputDirect, float DebugDrawDuration, ref FTransformDouble OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_TryStartClimb_Internal(nint @this, in FTransformDouble Trans, float DebugDrawDuration, ref FTransformDouble OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ESprintVaultType> __D_TrySprintVault_Internal(nint @this, float DebugDrawDuration, ref FTransformDouble OutTrans, ref float OutLongOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EClimbingArriveType> __D_TryClimbingArrives_Internal(nint @this, FVectorDouble InputDirect, float DebugDrawDuration, ref FTransformDouble OutTrans, bool NeedTryBlockUp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_ProcessClimbing_Internal(nint @this, FVectorDouble MoveSpeed, float DeltaTime, bool IsTryMove, float DebugDrawDuration, ref FTransformDouble OutTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetSafetyLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConfirmMove_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ClimbBlock_Internal(nint @this);

	static UKuroClimbObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroClimbObject");
	}

	protected UKuroClimbObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
