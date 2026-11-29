using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TriggerSphere")]
[UnrealStructLayout(1056, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1056)]
public class ATriggerSphere : ATriggerBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TriggerSphere";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ATriggerSphere()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ATriggerSphere(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ATriggerSphere()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TriggerSphere");
	}

	protected ATriggerSphere(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
