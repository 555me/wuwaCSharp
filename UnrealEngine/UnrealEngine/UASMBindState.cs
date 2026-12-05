using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMBindState")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UASMBindState : UASMConfigBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SMSystem.ASMBindState";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UASMBindState()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMBindState");
	}

	protected UASMBindState()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UASMBindState(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
