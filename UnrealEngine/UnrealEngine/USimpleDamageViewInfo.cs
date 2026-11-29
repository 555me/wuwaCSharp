using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.SimpleDamageViewInfo")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class USimpleDamageViewInfo : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayUI.SimpleDamageViewInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GeometryHandle;

	public unsafe UGeometryHandle? GeometryHandle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGeometryHandle>((void**)(NativePtr + __PropertyOffset_GeometryHandle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GeometryHandle), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USimpleDamageViewInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USimpleDamageViewInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USimpleDamageViewInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayUI.SimpleDamageViewInfo");
	}

	protected USimpleDamageViewInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
