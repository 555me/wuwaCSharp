using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.TextBuffer")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UTextBuffer : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.TextBuffer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextBuffer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextBuffer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UTextBuffer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.TextBuffer");
	}

	protected UTextBuffer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
