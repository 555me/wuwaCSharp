using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.LinkerPlaceholderFunction")]
[UnrealStructLayout(680, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 680)]
public class ULinkerPlaceholderFunction : UFunction, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.LinkerPlaceholderFunction";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULinkerPlaceholderFunction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULinkerPlaceholderFunction(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULinkerPlaceholderFunction()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.LinkerPlaceholderFunction");
	}

	protected ULinkerPlaceholderFunction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
