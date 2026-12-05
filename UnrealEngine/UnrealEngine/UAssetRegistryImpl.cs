using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.AssetRegistryImpl")]
[UnrealStructLayout(2152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2152)]
public class UAssetRegistryImpl : UObject, IUnrealUObject, IUnrealObject, IAssetRegistry, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IAssetRegistry;

	public new const string __ObjectPath = "/Script/AssetRegistry.AssetRegistryImpl";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IAssetRegistry.InterfaceOffset()
	{
		return __InterfaceOffset_IAssetRegistry;
	}

	public UAssetRegistryImpl()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAssetRegistryImpl(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAssetRegistryImpl()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AssetRegistry.AssetRegistryImpl");
	}

	protected UAssetRegistryImpl(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
