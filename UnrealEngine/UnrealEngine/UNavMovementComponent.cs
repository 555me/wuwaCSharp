using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.NavMovementComponent")]
[UnrealStructLayout(344, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 344)]
public abstract class UNavMovementComponent : UMovementComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.NavMovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FixedPathBrakingDistance;

	internal static int __PropertyOffset_bUpdateNavAgentWithOwnersCollision;

	internal static byte __PropertyMask_bUpdateNavAgentWithOwnersCollision;

	internal static int __PropertyOffset_bUseAccelerationForPaths;

	internal static byte __PropertyMask_bUseAccelerationForPaths;

	internal static int __PropertyOffset_bUseFixedBrakingDistanceForPaths;

	internal static byte __PropertyMask_bUseFixedBrakingDistanceForPaths;

	internal static int __PropertyOffset_PathFollowingComp;

	public unsafe float FixedPathBrakingDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FixedPathBrakingDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FixedPathBrakingDistance) = value;
		}
	}

	public unsafe bool bUpdateNavAgentWithOwnersCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateNavAgentWithOwnersCollision) & __PropertyMask_bUpdateNavAgentWithOwnersCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateNavAgentWithOwnersCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateNavAgentWithOwnersCollision) & ~__PropertyMask_bUpdateNavAgentWithOwnersCollision) | (value ? __PropertyMask_bUpdateNavAgentWithOwnersCollision : 0));
		}
	}

	public unsafe bool bUseAccelerationForPaths
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAccelerationForPaths) & __PropertyMask_bUseAccelerationForPaths) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAccelerationForPaths) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAccelerationForPaths) & ~__PropertyMask_bUseAccelerationForPaths) | (value ? __PropertyMask_bUseAccelerationForPaths : 0));
		}
	}

	public unsafe bool bUseFixedBrakingDistanceForPaths
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFixedBrakingDistanceForPaths) & __PropertyMask_bUseFixedBrakingDistanceForPaths) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFixedBrakingDistanceForPaths) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFixedBrakingDistanceForPaths) & ~__PropertyMask_bUseFixedBrakingDistanceForPaths) | (value ? __PropertyMask_bUseFixedBrakingDistanceForPaths : 0));
		}
	}

	public unsafe UObject? PathFollowingComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_PathFollowingComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PathFollowingComp), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void StopMovementKeepPathing()
	{
		__StopMovementKeepPathing_Internal(NativePtr);
	}

	public void StopActiveMovement()
	{
		__StopActiveMovement_Internal(NativePtr);
	}

	public bool IsSwimming()
	{
		return __IsSwimming_Internal(NativePtr);
	}

	public bool IsMovingOnGround()
	{
		return __IsMovingOnGround_Internal(NativePtr);
	}

	public bool IsFlying()
	{
		return __IsFlying_Internal(NativePtr);
	}

	public bool IsFalling()
	{
		return __IsFalling_Internal(NativePtr);
	}

	public bool IsCrouching()
	{
		return __IsCrouching_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMovementKeepPathing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopActiveMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSwimming_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMovingOnGround_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFlying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFalling_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCrouching_Internal(nint @this);

	static UNavMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.NavMovementComponent");
	}

	protected UNavMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UNavMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
