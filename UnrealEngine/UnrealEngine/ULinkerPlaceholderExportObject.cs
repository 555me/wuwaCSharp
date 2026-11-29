using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.LinkerPlaceholderExportObject")]
[UnrealStructLayout(248, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 248)]
public class ULinkerPlaceholderExportObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.LinkerPlaceholderExportObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULinkerPlaceholderExportObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULinkerPlaceholderExportObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULinkerPlaceholderExportObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.LinkerPlaceholderExportObject");
	}

	protected ULinkerPlaceholderExportObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
