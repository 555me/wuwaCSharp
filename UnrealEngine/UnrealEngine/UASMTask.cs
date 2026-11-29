using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMTask")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UASMTask : UASMConfigBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SMSystem.ASMTask";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UASMTask()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMTask");
	}

	protected UASMTask()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UASMTask(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
