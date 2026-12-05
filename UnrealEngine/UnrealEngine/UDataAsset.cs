using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DataAsset")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public abstract class UDataAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NativeClass;

	public unsafe TSubclassOf<UDataAsset> NativeClass
	{
		get
		{
			return *(TSubclassOf<UDataAsset>*)(NativePtr + __PropertyOffset_NativeClass);
		}
		set
		{
			*(TSubclassOf<UDataAsset>*)(NativePtr + __PropertyOffset_NativeClass) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DataAsset");
	}

	protected UDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
