using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlueprintFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UBlueprintFunctionLibrary : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlueprintFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBlueprintFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlueprintFunctionLibrary");
	}

	protected UBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
