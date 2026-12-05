using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PhysicsHandleComponent")]
[UnrealStructLayout(368, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 368)]
public class UPhysicsHandleComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PhysicsHandleComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GrabbedComponent;

	internal static int __PropertyOffset_bSoftAngularConstraint;

	internal static byte __PropertyMask_bSoftAngularConstraint;

	internal static int __PropertyOffset_bSoftLinearConstraint;

	internal static byte __PropertyMask_bSoftLinearConstraint;

	internal static int __PropertyOffset_bInterpolateTarget;

	internal static byte __PropertyMask_bInterpolateTarget;

	internal static int __PropertyOffset_LinearDamping;

	internal static int __PropertyOffset_LinearStiffness;

	internal static int __PropertyOffset_AngularDamping;

	internal static int __PropertyOffset_AngularStiffness;

	internal static int __PropertyOffset_InterpolationSpeed;

	public unsafe UPrimitiveComponent? GrabbedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_GrabbedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GrabbedComponent), value);
		}
	}

	public unsafe bool bSoftAngularConstraint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSoftAngularConstraint) & __PropertyMask_bSoftAngularConstraint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSoftAngularConstraint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSoftAngularConstraint) & ~__PropertyMask_bSoftAngularConstraint) | (value ? __PropertyMask_bSoftAngularConstraint : 0));
		}
	}

	public unsafe bool bSoftLinearConstraint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSoftLinearConstraint) & __PropertyMask_bSoftLinearConstraint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSoftLinearConstraint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSoftLinearConstraint) & ~__PropertyMask_bSoftLinearConstraint) | (value ? __PropertyMask_bSoftLinearConstraint : 0));
		}
	}

	public unsafe bool bInterpolateTarget
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInterpolateTarget) & __PropertyMask_bInterpolateTarget) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInterpolateTarget) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInterpolateTarget) & ~__PropertyMask_bInterpolateTarget) | (value ? __PropertyMask_bInterpolateTarget : 0));
		}
	}

	public unsafe float LinearDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LinearDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LinearDamping) = value;
		}
	}

	public unsafe float LinearStiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LinearStiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LinearStiffness) = value;
		}
	}

	public unsafe float AngularDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngularDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngularDamping) = value;
		}
	}

	public unsafe float AngularStiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngularStiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngularStiffness) = value;
		}
	}

	public unsafe float InterpolationSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InterpolationSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InterpolationSpeed) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPhysicsHandleComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPhysicsHandleComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTargetRotation(FRotator NewRotation)
	{
		__SetTargetRotation_Internal(NativePtr, NewRotation);
	}

	public void SetTargetLocationAndRotation(FVector NewLocation, FRotator NewRotation)
	{
		__SetTargetLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation);
	}

	public void SetTargetLocation(FVector NewLocation)
	{
		__SetTargetLocation_Internal(NativePtr, NewLocation);
	}

	public void SetLinearStiffness(float NewLinearStiffness)
	{
		__SetLinearStiffness_Internal(NativePtr, NewLinearStiffness);
	}

	public void SetLinearDamping(float NewLinearDamping)
	{
		__SetLinearDamping_Internal(NativePtr, NewLinearDamping);
	}

	public void SetInterpolationSpeed(float NewInterpolationSpeed)
	{
		__SetInterpolationSpeed_Internal(NativePtr, NewInterpolationSpeed);
	}

	public void SetAngularStiffness(float NewAngularStiffness)
	{
		__SetAngularStiffness_Internal(NativePtr, NewAngularStiffness);
	}

	public void SetAngularDamping(float NewAngularDamping)
	{
		__SetAngularDamping_Internal(NativePtr, NewAngularDamping);
	}

	public void ReleaseComponent()
	{
		__ReleaseComponent_Internal(NativePtr);
	}

	public void GrabComponentAtLocationWithRotation(UPrimitiveComponent? Component, FName InBoneName, FVector Location, FRotator Rotation)
	{
		__GrabComponentAtLocationWithRotation_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, InBoneName, Location, Rotation);
	}

	public void GrabComponentAtLocation(UPrimitiveComponent? Component, FName InBoneName, FVector GrabLocation)
	{
		__GrabComponentAtLocation_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, InBoneName, GrabLocation);
	}

	public void GrabComponent(UPrimitiveComponent? Component, FName InBoneName, FVector GrabLocation, bool bConstrainRotation)
	{
		__GrabComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, InBoneName, GrabLocation, bConstrainRotation);
	}

	public unsafe void GetTargetLocationAndRotation(ref FVector TargetLocation, ref FRotator TargetRotation)
	{
		fixed (FVector* ptr = &TargetLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &TargetRotation)
			{
				void* ptr4 = ptr3;
				__GetTargetLocationAndRotation_Internal(NativePtr, ref TargetLocation, ref TargetRotation);
			}
		}
	}

	public UPrimitiveComponent? GetGrabbedComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(__GetGrabbedComponent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetRotation_Internal(nint @this, FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetLocationAndRotation_Internal(nint @this, FVector NewLocation, FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetLocation_Internal(nint @this, FVector NewLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearStiffness_Internal(nint @this, float NewLinearStiffness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearDamping_Internal(nint @this, float NewLinearDamping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInterpolationSpeed_Internal(nint @this, float NewInterpolationSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularStiffness_Internal(nint @this, float NewAngularStiffness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularDamping_Internal(nint @this, float NewAngularDamping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GrabComponentAtLocationWithRotation_Internal(nint @this, nint Component, FName InBoneName, FVector Location, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GrabComponentAtLocation_Internal(nint @this, nint Component, FName InBoneName, FVector GrabLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GrabComponent_Internal(nint @this, nint Component, FName InBoneName, FVector GrabLocation, bool bConstrainRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTargetLocationAndRotation_Internal(nint @this, ref FVector TargetLocation, ref FRotator TargetRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGrabbedComponent_Internal(nint @this);

	static UPhysicsHandleComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PhysicsHandleComponent");
	}

	protected UPhysicsHandleComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
