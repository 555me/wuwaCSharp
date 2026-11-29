using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.LinkerPlaceholderClass")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class ULinkerPlaceholderClass : UClass, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.LinkerPlaceholderClass";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULinkerPlaceholderClass()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULinkerPlaceholderClass(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULinkerPlaceholderClass()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.LinkerPlaceholderClass");
	}

	protected ULinkerPlaceholderClass(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
