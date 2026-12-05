#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.SpineAtlasAsset")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class USpineAtlasAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.SpineAtlasAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_atlasPages;

	private TArray<UTexture2D>? _atlasPages;

	internal static int __PropertyOffset_rawData;

	internal static int __PropertyOffset_atlasFileName;

	public TArray<UTexture2D> atlasPages
	{
		get
		{
			FastCheckIsValid();
			return _atlasPages ?? (_atlasPages = new TArray<UTexture2D>(NativePtr + __PropertyOffset_atlasPages, this));
		}
		set
		{
			atlasPages.CopyAssign(value);
		}
	}

	public unsafe string rawData
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_rawData));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_rawData), value);
		}
	}

	public unsafe FName atlasFileName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_atlasFileName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_atlasFileName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpineAtlasAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpineAtlasAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USpineAtlasAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.SpineAtlasAsset");
	}

	protected USpineAtlasAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
