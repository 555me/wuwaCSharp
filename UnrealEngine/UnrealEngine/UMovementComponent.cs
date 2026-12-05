using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MovementComponent")]
[UnrealStructLayout(264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 264)]
public abstract class UMovementComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UpdatedComponent;

	internal static int __PropertyOffset_UpdatedPrimitive;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_PlaneConstraintNormal;

	internal static int __PropertyOffset_PlaneConstraintOrigin;

	internal static int __PropertyOffset_bUpdateOnlyIfRendered;

	internal static byte __PropertyMask_bUpdateOnlyIfRendered;

	internal static int __PropertyOffset_bAutoUpdateTickRegistration;

	internal static byte __PropertyMask_bAutoUpdateTickRegistration;

	internal static int __PropertyOffset_bTickBeforeOwner;

	internal static byte __PropertyMask_bTickBeforeOwner;

	internal static int __PropertyOffset_bAutoRegisterUpdatedComponent;

	internal static byte __PropertyMask_bAutoRegisterUpdatedComponent;

	internal static int __PropertyOffset_bConstrainToPlane;

	internal static byte __PropertyMask_bConstrainToPlane;

	internal static int __PropertyOffset_bSnapToPlaneAtStart;

	internal static byte __PropertyMask_bSnapToPlaneAtStart;

	internal static int __PropertyOffset_bAutoRegisterPhysicsVolumeUpdates;

	internal static byte __PropertyMask_bAutoRegisterPhysicsVolumeUpdates;

	internal static int __PropertyOffset_bComponentShouldUpdatePhysicsVolume;

	internal static byte __PropertyMask_bComponentShouldUpdatePhysicsVolume;

	internal static int __PropertyOffset_bEnableSweepWhenResolvePenetration;

	internal static byte __PropertyMask_bEnableSweepWhenResolvePenetration;

	public unsafe USceneComponent? UpdatedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_UpdatedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UpdatedComponent), value);
		}
	}

	public unsafe UPrimitiveComponent? UpdatedPrimitive
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_UpdatedPrimitive));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UpdatedPrimitive), value);
		}
	}

	public unsafe FVector Velocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Velocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Velocity) = value;
		}
	}

	public unsafe FVector PlaneConstraintNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PlaneConstraintNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PlaneConstraintNormal) = value;
		}
	}

	public unsafe FVector PlaneConstraintOrigin
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PlaneConstraintOrigin);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PlaneConstraintOrigin) = value;
		}
	}

	public unsafe bool bUpdateOnlyIfRendered
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateOnlyIfRendered) & __PropertyMask_bUpdateOnlyIfRendered) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateOnlyIfRendered) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateOnlyIfRendered) & ~__PropertyMask_bUpdateOnlyIfRendered) | (value ? __PropertyMask_bUpdateOnlyIfRendered : 0));
		}
	}

	public unsafe bool bAutoUpdateTickRegistration
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoUpdateTickRegistration) & __PropertyMask_bAutoUpdateTickRegistration) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoUpdateTickRegistration) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoUpdateTickRegistration) & ~__PropertyMask_bAutoUpdateTickRegistration) | (value ? __PropertyMask_bAutoUpdateTickRegistration : 0));
		}
	}

	public unsafe bool bTickBeforeOwner
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickBeforeOwner) & __PropertyMask_bTickBeforeOwner) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickBeforeOwner) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickBeforeOwner) & ~__PropertyMask_bTickBeforeOwner) | (value ? __PropertyMask_bTickBeforeOwner : 0));
		}
	}

	public unsafe bool bAutoRegisterUpdatedComponent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoRegisterUpdatedComponent) & __PropertyMask_bAutoRegisterUpdatedComponent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoRegisterUpdatedComponent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoRegisterUpdatedComponent) & ~__PropertyMask_bAutoRegisterUpdatedComponent) | (value ? __PropertyMask_bAutoRegisterUpdatedComponent : 0));
		}
	}

	public unsafe bool bConstrainToPlane
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConstrainToPlane) & __PropertyMask_bConstrainToPlane) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConstrainToPlane) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConstrainToPlane) & ~__PropertyMask_bConstrainToPlane) | (value ? __PropertyMask_bConstrainToPlane : 0));
		}
	}

	public unsafe bool bSnapToPlaneAtStart
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSnapToPlaneAtStart) & __PropertyMask_bSnapToPlaneAtStart) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSnapToPlaneAtStart) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSnapToPlaneAtStart) & ~__PropertyMask_bSnapToPlaneAtStart) | (value ? __PropertyMask_bSnapToPlaneAtStart : 0));
		}
	}

	public unsafe bool bAutoRegisterPhysicsVolumeUpdates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoRegisterPhysicsVolumeUpdates) & __PropertyMask_bAutoRegisterPhysicsVolumeUpdates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoRegisterPhysicsVolumeUpdates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoRegisterPhysicsVolumeUpdates) & ~__PropertyMask_bAutoRegisterPhysicsVolumeUpdates) | (value ? __PropertyMask_bAutoRegisterPhysicsVolumeUpdates : 0));
		}
	}

	public unsafe bool bComponentShouldUpdatePhysicsVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bComponentShouldUpdatePhysicsVolume) & __PropertyMask_bComponentShouldUpdatePhysicsVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bComponentShouldUpdatePhysicsVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bComponentShouldUpdatePhysicsVolume) & ~__PropertyMask_bComponentShouldUpdatePhysicsVolume) | (value ? __PropertyMask_bComponentShouldUpdatePhysicsVolume : 0));
		}
	}

	public unsafe bool bEnableSweepWhenResolvePenetration
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableSweepWhenResolvePenetration) & __PropertyMask_bEnableSweepWhenResolvePenetration) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableSweepWhenResolvePenetration) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableSweepWhenResolvePenetration) & ~__PropertyMask_bEnableSweepWhenResolvePenetration) | (value ? __PropertyMask_bEnableSweepWhenResolvePenetration : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void StopMovementImmediately()
	{
		__StopMovementImmediately_Internal(NativePtr);
	}

	public void SnapUpdatedComponentToPlane()
	{
		__SnapUpdatedComponentToPlane_Internal(NativePtr);
	}

	public void SetUpdatedComponent(USceneComponent? NewUpdatedComponent)
	{
		__SetUpdatedComponent_Internal(NativePtr, NewUpdatedComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPlaneConstraintOrigin(FVector PlaneOrigin)
	{
		__SetPlaneConstraintOrigin_Internal(NativePtr, PlaneOrigin);
	}

	public void SetPlaneConstraintNormal(FVector PlaneNormal)
	{
		__SetPlaneConstraintNormal_Internal(NativePtr, PlaneNormal);
	}

	public void SetPlaneConstraintFromVectors(FVector Forward, FVector Up)
	{
		__SetPlaneConstraintFromVectors_Internal(NativePtr, Forward, Up);
	}

	public void SetPlaneConstraintEnabled(bool bEnabled)
	{
		__SetPlaneConstraintEnabled_Internal(NativePtr, bEnabled);
	}

	public bool K2_MoveUpdatedComponent(FVector Delta, FRotator NewRotation, ref FHitResult? OutHit, bool bSweep = true, bool bTeleport = false)
	{
		return __K2_MoveUpdatedComponent_Internal(NativePtr, Delta, NewRotation, (OutHit ?? new FHitResult()).NativePtr, bSweep, bTeleport);
	}

	public float K2_GetModifiedMaxSpeed()
	{
		return __K2_GetModifiedMaxSpeed_Internal(NativePtr);
	}

	public float K2_GetMaxSpeedModifier()
	{
		return __K2_GetMaxSpeedModifier_Internal(NativePtr);
	}

	public bool IsExceedingMaxSpeed(float MaxSpeed)
	{
		return __IsExceedingMaxSpeed_Internal(NativePtr, MaxSpeed);
	}

	public FVector GetPlaneConstraintOrigin()
	{
		return __GetPlaneConstraintOrigin_Internal(NativePtr);
	}

	public FVector GetPlaneConstraintNormal()
	{
		return __GetPlaneConstraintNormal_Internal(NativePtr);
	}

	public float GetMaxSpeed()
	{
		return __GetMaxSpeed_Internal(NativePtr);
	}

	public float GetGravityZ()
	{
		return __GetGravityZ_Internal(NativePtr);
	}

	public FVector ConstrainNormalToPlane(FVector Normal)
	{
		return __ConstrainNormalToPlane_Internal(NativePtr, Normal);
	}

	public FVector ConstrainLocationToPlane(FVector Location)
	{
		return __ConstrainLocationToPlane_Internal(NativePtr, Location);
	}

	public FVector ConstrainDirectionToPlane(FVector Direction)
	{
		return __ConstrainDirectionToPlane_Internal(NativePtr, Direction);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMovementImmediately_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SnapUpdatedComponentToPlane_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpdatedComponent_Internal(nint @this, nint NewUpdatedComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaneConstraintOrigin_Internal(nint @this, FVector PlaneOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaneConstraintNormal_Internal(nint @this, FVector PlaneNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaneConstraintFromVectors_Internal(nint @this, FVector Forward, FVector Up);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaneConstraintEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_MoveUpdatedComponent_Internal(nint @this, FVector Delta, FRotator NewRotation, nint OutHit, bool bSweep, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetModifiedMaxSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetMaxSpeedModifier_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsExceedingMaxSpeed_Internal(nint @this, float MaxSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPlaneConstraintOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPlaneConstraintNormal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGravityZ_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ConstrainNormalToPlane_Internal(nint @this, FVector Normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ConstrainLocationToPlane_Internal(nint @this, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ConstrainDirectionToPlane_Internal(nint @this, FVector Direction);

	static UMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MovementComponent");
	}

	protected UMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
