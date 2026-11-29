using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Volume")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public abstract class AVolume : ABrush, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Volume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static AVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Volume");
	}

	protected AVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected AVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
