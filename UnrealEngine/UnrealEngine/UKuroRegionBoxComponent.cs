using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroRegionBoxComponent")]
[UnrealStructLayout(592, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 592)]
public class UKuroRegionBoxComponent : UKuroRegionShapeComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroRegionBoxComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BoxExtent;

	public unsafe FVector BoxExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BoxExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BoxExtent) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRegionBoxComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRegionBoxComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroRegionBoxComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroRegionBoxComponent");
	}

	protected UKuroRegionBoxComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
