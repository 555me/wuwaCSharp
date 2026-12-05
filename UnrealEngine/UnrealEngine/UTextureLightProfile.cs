using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextureLightProfile")]
[UnrealStructLayout(4240, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4240)]
public class UTextureLightProfile : UTexture2D, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TextureLightProfile";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Brightness;

	internal static int __PropertyOffset_TextureMultiplier;

	public unsafe float Brightness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Brightness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Brightness) = value;
		}
	}

	public unsafe float TextureMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TextureMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TextureMultiplier) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextureLightProfile()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextureLightProfile(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UTextureLightProfile()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TextureLightProfile");
	}

	protected UTextureLightProfile(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
