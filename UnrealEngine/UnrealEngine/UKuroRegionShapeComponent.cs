using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroRegionShapeComponent")]
[UnrealStructLayout(576, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 576)]
public abstract class UKuroRegionShapeComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroRegionShapeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKuroRegionShapeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroRegionShapeComponent");
	}

	protected UKuroRegionShapeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKuroRegionShapeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
