using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimCompositeBase")]
[UnrealStructLayout(440, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 440)]
public abstract class UAnimCompositeBase : UAnimSequenceBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimCompositeBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UAnimCompositeBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimCompositeBase");
	}

	protected UAnimCompositeBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAnimCompositeBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
