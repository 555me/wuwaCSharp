using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.KuroAnimInstanceVehicle")]
[UnrealStructLayout(2736, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2736)]
public class UKuroAnimInstanceVehicle : UKuroAnimInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroVehicle.KuroAnimInstanceVehicle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LogicParams;

	internal static int __PropertyOffset_BaseVehicle;

	internal static int __PropertyOffset_DeltaTime;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_bIsAutonomousProxy;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_bIsMovedLocation;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_ActorForward;

	internal static int __PropertyOffset_bHasDriver;

	public unsafe UAbpLogicParams? LogicParams
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAbpLogicParams>((void**)(NativePtr + __PropertyOffset_LogicParams));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LogicParams), value);
		}
	}

	public unsafe AKuroBaseVehicle? BaseVehicle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKuroBaseVehicle>((void**)(NativePtr + __PropertyOffset_BaseVehicle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BaseVehicle), value);
		}
	}

	public unsafe float DeltaTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DeltaTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DeltaTime) = value;
		}
	}

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public unsafe bool bIsAutonomousProxy
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAutonomousProxy);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAutonomousProxy) = value;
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

	public unsafe bool bIsMovedLocation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsMovedLocation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsMovedLocation) = value;
		}
	}

	public unsafe FVector Acceleration
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe FVector ActorForward
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ActorForward);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ActorForward) = value;
		}
	}

	public unsafe bool bHasDriver
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasDriver);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasDriver) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimInstanceVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimInstanceVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetDriver(ABaseCharacter? InDriver)
	{
		__SetDriver_Internal(NativePtr, InDriver?.NativePtr ?? IntPtr.Zero);
	}

	public ABaseCharacter? GetDriver()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ABaseCharacter>(__GetDriver_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDriver_Internal(nint @this, nint InDriver);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDriver_Internal(nint @this);

	static UKuroAnimInstanceVehicle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVehicle.KuroAnimInstanceVehicle");
	}

	protected UKuroAnimInstanceVehicle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
