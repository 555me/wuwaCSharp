using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsComponentBase")]
[UnrealStructLayout(736, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 736)]
public abstract class UKuroFauxPhysicsComponentBase : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsComponentBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bStartDisabled;

	internal static int __PropertyOffset_bIgnoreActorTimeDilation;

	internal static int __PropertyOffset_bStopVelocityWhenDisabled;

	internal static int __PropertyOffset_PreventSleepFrameAfterWake;

	internal static int __PropertyOffset_MaxStepTime;

	public unsafe bool bStartDisabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStartDisabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStartDisabled) = value;
		}
	}

	public unsafe bool bIgnoreActorTimeDilation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreActorTimeDilation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreActorTimeDilation) = value;
		}
	}

	public unsafe bool bStopVelocityWhenDisabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStopVelocityWhenDisabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStopVelocityWhenDisabled) = value;
		}
	}

	public unsafe float PreventSleepFrameAfterWake
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PreventSleepFrameAfterWake);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PreventSleepFrameAfterWake) = value;
		}
	}

	public unsafe float MaxStepTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxStepTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxStepTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void Wake()
	{
		__Wake_Internal(NativePtr);
	}

	public void Sleep()
	{
		__Sleep_Internal(NativePtr);
	}

	public void ResetPhysics()
	{
		__ResetPhysics_Internal(NativePtr);
	}

	public void ResetInternalState()
	{
		__ResetInternalState_Internal(NativePtr);
	}

	public void ResetForces()
	{
		__ResetForces_Internal(NativePtr);
	}

	public void RemoveAllDisablers()
	{
		__RemoveAllDisablers_Internal(NativePtr);
	}

	public bool IsSleeping()
	{
		return __IsSleeping_Internal(NativePtr);
	}

	public bool IsEnabled()
	{
		return __IsEnabled_Internal(NativePtr);
	}

	public bool HasFauxPhysicsControl()
	{
		return __HasFauxPhysicsControl_Internal(NativePtr);
	}

	public bool CanSleep()
	{
		return __CanSleep_Internal(NativePtr);
	}

	public void ApplyMovement(in FVector Origin, in FVector Movement)
	{
		__ApplyMovement_Internal(NativePtr, in Origin, in Movement);
	}

	public void ApplyImpulse(in FVector Origin, in FVector Impulse)
	{
		__ApplyImpulse_Internal(NativePtr, in Origin, in Impulse);
	}

	public void ApplyForce(in FVector Origin, in FVector Force)
	{
		__ApplyForce_Internal(NativePtr, in Origin, in Force);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Wake_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Sleep_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetPhysics_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetInternalState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetForces_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllDisablers_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSleeping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasFauxPhysicsControl_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanSleep_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyMovement_Internal(nint @this, in FVector Origin, in FVector Movement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyImpulse_Internal(nint @this, in FVector Origin, in FVector Impulse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyForce_Internal(nint @this, in FVector Origin, in FVector Force);

	static UKuroFauxPhysicsComponentBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsComponentBase");
	}

	protected UKuroFauxPhysicsComponentBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKuroFauxPhysicsComponentBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
