using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroEffectMakerANS : UKuroAnimNotifyState, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_Attached;

	internal static int __PropertyOffset_AttachLocationOnly;

	internal static int __PropertyOffset_SocketName;

	internal static int __PropertyOffset_AttachLocationTime;

	internal static int __PropertyOffset_AttachRotationTime;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public unsafe FVector Scale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public unsafe bool Attached
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Attached);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Attached) = value;
		}
	}

	public unsafe bool AttachLocationOnly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachLocationOnly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachLocationOnly) = value;
		}
	}

	public unsafe FName SocketName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SocketName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SocketName) = value;
		}
	}

	public unsafe float AttachLocationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttachLocationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttachLocationTime) = value;
		}
	}

	public unsafe float AttachRotationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttachRotationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttachRotationTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectMakerANS()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectMakerANS(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroEffectMakerANS()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS");
	}

	protected UKuroEffectMakerANS(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
