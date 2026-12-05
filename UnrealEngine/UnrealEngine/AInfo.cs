using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Info")]
[UnrealStructLayout(1048, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1048)]
public abstract class AInfo : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Info";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static AInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Info");
	}

	protected AInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected AInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
