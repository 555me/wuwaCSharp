using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimInstanceChar")]
[UnrealStructLayout(2784, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2784)]
public class UKuroAnimInstanceChar : UKuroAnimInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimInstanceChar";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LogicParams;

	internal static int __PropertyOffset_BaseCharacter;

	internal static int __PropertyOffset_DeltaTime;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_bIsAutonomousProxy;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_bIsMovedLocation;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_ActorForward;

	internal static int __PropertyOffset_OnJumpSpeed;

	internal static int __PropertyOffset_bStunned;

	internal static int __PropertyOffset_LowerBodyRotator;

	internal static int __PropertyOffset_LocationProxy;

	internal static int __PropertyOffset_SightLockMode;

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

	public unsafe ABaseCharacter? BaseCharacter
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(NativePtr + __PropertyOffset_BaseCharacter));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BaseCharacter), value);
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

	public unsafe float OnJumpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OnJumpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OnJumpSpeed) = value;
		}
	}

	public unsafe bool bStunned
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStunned);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStunned) = value;
		}
	}

	public unsafe FRotator LowerBodyRotator
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_LowerBodyRotator);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_LowerBodyRotator) = value;
		}
	}

	public unsafe FVectorDouble LocationProxy
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_LocationProxy);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_LocationProxy) = value;
		}
	}

	public unsafe SightLockMode SightLockMode
	{
		get
		{
			return *(SightLockMode*)(NativePtr + __PropertyOffset_SightLockMode);
		}
		set
		{
			*(SightLockMode*)(NativePtr + __PropertyOffset_SightLockMode) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimInstanceChar()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimInstanceChar(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroAnimInstanceChar()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimInstanceChar");
	}

	protected UKuroAnimInstanceChar(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
