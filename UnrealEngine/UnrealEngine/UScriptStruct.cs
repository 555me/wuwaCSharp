using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.ScriptStruct")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UScriptStruct : UStruct, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.ScriptStruct";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UScriptStruct()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UScriptStruct(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UScriptStruct()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.ScriptStruct");
	}

	protected UScriptStruct(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
