using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AssetImportData")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class UAssetImportData : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AssetImportData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAssetImportData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAssetImportData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAssetImportData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AssetImportData");
	}

	protected UAssetImportData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
