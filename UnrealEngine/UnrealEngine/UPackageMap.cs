using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.PackageMap")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public abstract class UPackageMap : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.PackageMap";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UPackageMap()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.PackageMap");
	}

	protected UPackageMap()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UPackageMap(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
