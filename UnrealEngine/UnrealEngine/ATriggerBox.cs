using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TriggerBox")]
[UnrealStructLayout(1056, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1056)]
public class ATriggerBox : ATriggerBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TriggerBox";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ATriggerBox()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ATriggerBox(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ATriggerBox()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TriggerBox");
	}

	protected ATriggerBox(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
