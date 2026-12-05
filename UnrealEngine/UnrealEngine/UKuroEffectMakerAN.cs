using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerAN")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroEffectMakerAN : UKuroAnimNotify, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerAN";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_Attached;

	internal static int __PropertyOffset_AttachLocationOnly;

	internal static int __PropertyOffset_SocketName;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectMakerAN()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectMakerAN(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroEffectMakerAN()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerAN");
	}

	protected UKuroEffectMakerAN(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
