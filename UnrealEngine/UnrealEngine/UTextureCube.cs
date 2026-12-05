using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextureCube")]
[UnrealStructLayout(4208, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4208)]
public class UTextureCube : UTexture, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TextureCube";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextureCube()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextureCube(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UTextureCube()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TextureCube");
	}

	protected UTextureCube(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
