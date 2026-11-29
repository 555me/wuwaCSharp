using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ScriptViewportClient")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UScriptViewportClient : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ScriptViewportClient";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UScriptViewportClient()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UScriptViewportClient(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UScriptViewportClient()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ScriptViewportClient");
	}

	protected UScriptViewportClient(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
