using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMAction")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UASMAction : UASMConfigBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SMSystem.ASMAction";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UASMAction()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMAction");
	}

	protected UASMAction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UASMAction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
