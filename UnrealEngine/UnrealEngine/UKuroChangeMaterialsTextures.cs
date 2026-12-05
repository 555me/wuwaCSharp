#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroChangeMaterialsTextures")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroChangeMaterialsTextures : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroChangeMaterialsTextures";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletalMeshName;

	internal static int __PropertyOffset_ParameterName;

	internal static int __PropertyOffset_Textures;

	private TArray<TSoftObjectPtr<UTexture2D>>? _Textures;

	public unsafe string SkeletalMeshName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SkeletalMeshName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SkeletalMeshName), value);
		}
	}

	public unsafe FName ParameterName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ParameterName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ParameterName) = value;
		}
	}

	public TArray<TSoftObjectPtr<UTexture2D>> Textures
	{
		get
		{
			FastCheckIsValid();
			return _Textures ?? (_Textures = new TArray<TSoftObjectPtr<UTexture2D>>(NativePtr + __PropertyOffset_Textures, this));
		}
		set
		{
			Textures.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroChangeMaterialsTextures()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroChangeMaterialsTextures(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroChangeMaterialsTextures()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroChangeMaterialsTextures");
	}

	protected UKuroChangeMaterialsTextures(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
