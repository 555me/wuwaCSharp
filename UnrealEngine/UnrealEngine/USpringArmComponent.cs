using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SpringArmComponent")]
[UnrealStructLayout(720, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 720)]
public class USpringArmComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SpringArmComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetArmLength;

	internal static int __PropertyOffset_SocketOffset;

	internal static int __PropertyOffset_TargetOffset;

	internal static int __PropertyOffset_ProbeSize;

	internal static int __PropertyOffset_ProbeChannel;

	internal static int __PropertyOffset_bDoCollisionTest;

	internal static byte __PropertyMask_bDoCollisionTest;

	internal static int __PropertyOffset_bUsePawnControlRotation;

	internal static byte __PropertyMask_bUsePawnControlRotation;

	internal static int __PropertyOffset_bInheritPitch;

	internal static byte __PropertyMask_bInheritPitch;

	internal static int __PropertyOffset_bInheritYaw;

	internal static byte __PropertyMask_bInheritYaw;

	internal static int __PropertyOffset_bInheritRoll;

	internal static byte __PropertyMask_bInheritRoll;

	internal static int __PropertyOffset_bEnableCameraLag;

	internal static byte __PropertyMask_bEnableCameraLag;

	internal static int __PropertyOffset_bEnableCameraRotationLag;

	internal static byte __PropertyMask_bEnableCameraRotationLag;

	internal static int __PropertyOffset_bUseCameraLagSubstepping;

	internal static byte __PropertyMask_bUseCameraLagSubstepping;

	internal static int __PropertyOffset_bDrawDebugLagMarkers;

	internal static byte __PropertyMask_bDrawDebugLagMarkers;

	internal static int __PropertyOffset_CameraLagSpeed;

	internal static int __PropertyOffset_CameraRotationLagSpeed;

	internal static int __PropertyOffset_CameraRotationLagSpeedPercent;

	internal static int __PropertyOffset_CameraLagMaxTimeStep;

	internal static int __PropertyOffset_CameraLagMaxDistance;

	public unsafe float TargetArmLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TargetArmLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TargetArmLength) = value;
		}
	}

	public unsafe FVector SocketOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SocketOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SocketOffset) = value;
		}
	}

	public unsafe FVector TargetOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_TargetOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_TargetOffset) = value;
		}
	}

	public unsafe float ProbeSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ProbeSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ProbeSize) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> ProbeChannel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ProbeChannel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ProbeChannel) = value;
		}
	}

	public unsafe bool bDoCollisionTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDoCollisionTest) & __PropertyMask_bDoCollisionTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDoCollisionTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDoCollisionTest) & ~__PropertyMask_bDoCollisionTest) | (value ? __PropertyMask_bDoCollisionTest : 0));
		}
	}

	public unsafe bool bUsePawnControlRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsePawnControlRotation) & __PropertyMask_bUsePawnControlRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsePawnControlRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsePawnControlRotation) & ~__PropertyMask_bUsePawnControlRotation) | (value ? __PropertyMask_bUsePawnControlRotation : 0));
		}
	}

	public unsafe bool bInheritPitch
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInheritPitch) & __PropertyMask_bInheritPitch) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInheritPitch) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInheritPitch) & ~__PropertyMask_bInheritPitch) | (value ? __PropertyMask_bInheritPitch : 0));
		}
	}

	public unsafe bool bInheritYaw
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInheritYaw) & __PropertyMask_bInheritYaw) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInheritYaw) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInheritYaw) & ~__PropertyMask_bInheritYaw) | (value ? __PropertyMask_bInheritYaw : 0));
		}
	}

	public unsafe bool bInheritRoll
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInheritRoll) & __PropertyMask_bInheritRoll) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInheritRoll) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInheritRoll) & ~__PropertyMask_bInheritRoll) | (value ? __PropertyMask_bInheritRoll : 0));
		}
	}

	public unsafe bool bEnableCameraLag
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCameraLag) & __PropertyMask_bEnableCameraLag) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCameraLag) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCameraLag) & ~__PropertyMask_bEnableCameraLag) | (value ? __PropertyMask_bEnableCameraLag : 0));
		}
	}

	public unsafe bool bEnableCameraRotationLag
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCameraRotationLag) & __PropertyMask_bEnableCameraRotationLag) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCameraRotationLag) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCameraRotationLag) & ~__PropertyMask_bEnableCameraRotationLag) | (value ? __PropertyMask_bEnableCameraRotationLag : 0));
		}
	}

	public unsafe bool bUseCameraLagSubstepping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCameraLagSubstepping) & __PropertyMask_bUseCameraLagSubstepping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCameraLagSubstepping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCameraLagSubstepping) & ~__PropertyMask_bUseCameraLagSubstepping) | (value ? __PropertyMask_bUseCameraLagSubstepping : 0));
		}
	}

	public unsafe bool bDrawDebugLagMarkers
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDebugLagMarkers) & __PropertyMask_bDrawDebugLagMarkers) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDebugLagMarkers) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDebugLagMarkers) & ~__PropertyMask_bDrawDebugLagMarkers) | (value ? __PropertyMask_bDrawDebugLagMarkers : 0));
		}
	}

	public unsafe float CameraLagSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraLagSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraLagSpeed) = value;
		}
	}

	public unsafe float CameraRotationLagSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraRotationLagSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraRotationLagSpeed) = value;
		}
	}

	public unsafe float CameraRotationLagSpeedPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraRotationLagSpeedPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraRotationLagSpeedPercent) = value;
		}
	}

	public unsafe float CameraLagMaxTimeStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraLagMaxTimeStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraLagMaxTimeStep) = value;
		}
	}

	public unsafe float CameraLagMaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraLagMaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraLagMaxDistance) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpringArmComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpringArmComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool IsCollisionFixApplied()
	{
		return __IsCollisionFixApplied_Internal(NativePtr);
	}

	public FVector GetUnfixedCameraPosition()
	{
		return __GetUnfixedCameraPosition_Internal(NativePtr);
	}

	public FRotator GetTargetRotation()
	{
		return __GetTargetRotation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCollisionFixApplied_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUnfixedCameraPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetTargetRotation_Internal(nint @this);

	static USpringArmComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SpringArmComponent");
	}

	protected USpringArmComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
