using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelMaterialController")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public class UEffectModelMaterialController : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelMaterialController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaterialControllerData;

	internal static int __PropertyOffset_MaterialControllerGroupData;

	public unsafe UKuroMaterialControllerDataAsset? MaterialControllerData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerDataAsset>((void**)(NativePtr + __PropertyOffset_MaterialControllerData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialControllerData), value);
		}
	}

	public unsafe UKuroMaterialControllerDataAsset? MaterialControllerGroupData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerDataAsset>((void**)(NativePtr + __PropertyOffset_MaterialControllerGroupData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialControllerGroupData), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelMaterialController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelMaterialController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelMaterialController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelMaterialController");
	}

	protected UEffectModelMaterialController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
