#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroBpDataAssetGroup")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroBpDataAssetGroup : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroBpDataAssetGroup";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Data;

	private TArray<UKuroBpDataAsset>? _Data;

	public TArray<UKuroBpDataAsset> Data
	{
		get
		{
			FastCheckIsValid();
			return _Data ?? (_Data = new TArray<UKuroBpDataAsset>(NativePtr + __PropertyOffset_Data, this));
		}
		set
		{
			Data.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBpDataAssetGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBpDataAssetGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroBpDataAssetGroup()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroBpDataAssetGroup");
	}

	protected UKuroBpDataAssetGroup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
