using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.NumericProperty")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class UNumericProperty : UProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.NumericProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UNumericProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.NumericProperty");
	}

	protected UNumericProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UNumericProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
