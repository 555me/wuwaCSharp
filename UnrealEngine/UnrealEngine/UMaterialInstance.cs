#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInstance")]
[UnrealStructLayout(2008, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2008)]
public abstract class UMaterialInstance : UMaterialInterface, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MaterialInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PhysMaterial;

	internal static int __PropertyOffset_PhysicalMaterialMap;

	private TFixedArray<UPhysicalMaterial>? _PhysicalMaterialMap;

	internal static int __PropertyOffset_Parent;

	internal static int __PropertyOffset_bHasStaticPermutationResource;

	internal static byte __PropertyMask_bHasStaticPermutationResource;

	internal static int __PropertyOffset_bOverrideSubsurfaceProfile;

	internal static byte __PropertyMask_bOverrideSubsurfaceProfile;

	internal static int __PropertyOffset_TextureParameterValues;

	private TArray<FTextureParameterValue>? _TextureParameterValues;

	internal static int __PropertyOffset_SubMaterialCount;

	internal static int __PropertyOffset_CombineAtlasSize;

	internal static int __PropertyOffset_ScalarParameterOffsets;

	private TArray<int>? _ScalarParameterOffsets;

	internal static int __PropertyOffset_VectorParameterOffsets;

	private TArray<int>? _VectorParameterOffsets;

	internal static int __PropertyOffset_UVScaleOffsetInfos;

	private TArray<FVector4>? _UVScaleOffsetInfos;

	internal static int __PropertyOffset_UsageFlagWarnings;

	internal static int __PropertyOffset_CachedReferencedTextures;

	private TArray<UObject>? _CachedReferencedTextures;

	public unsafe UPhysicalMaterial? PhysMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_PhysMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysMaterial), value);
		}
	}

	public TFixedArray<UPhysicalMaterial> PhysicalMaterialMap
	{
		get
		{
			FastCheckIsValid();
			return _PhysicalMaterialMap ?? (_PhysicalMaterialMap = new TFixedArray<UPhysicalMaterial>(NativePtr + __PropertyOffset_PhysicalMaterialMap, 8, this));
		}
		set
		{
			PhysicalMaterialMap.CopyAssign(value);
		}
	}

	public unsafe UMaterialInterface? Parent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_Parent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Parent), value);
		}
	}

	public unsafe bool bHasStaticPermutationResource
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasStaticPermutationResource) & __PropertyMask_bHasStaticPermutationResource) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasStaticPermutationResource) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasStaticPermutationResource) & ~__PropertyMask_bHasStaticPermutationResource) | (value ? __PropertyMask_bHasStaticPermutationResource : 0));
		}
	}

	public unsafe bool bOverrideSubsurfaceProfile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideSubsurfaceProfile) & __PropertyMask_bOverrideSubsurfaceProfile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideSubsurfaceProfile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideSubsurfaceProfile) & ~__PropertyMask_bOverrideSubsurfaceProfile) | (value ? __PropertyMask_bOverrideSubsurfaceProfile : 0));
		}
	}

	public TArray<FTextureParameterValue> TextureParameterValues
	{
		get
		{
			FastCheckIsValid();
			return _TextureParameterValues ?? (_TextureParameterValues = new TArray<FTextureParameterValue>(NativePtr + __PropertyOffset_TextureParameterValues, this));
		}
		set
		{
			TextureParameterValues.CopyAssign(value);
		}
	}

	public unsafe int SubMaterialCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubMaterialCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubMaterialCount) = value;
		}
	}

	public unsafe FIntPoint CombineAtlasSize
	{
		get
		{
			return *(FIntPoint*)(NativePtr + __PropertyOffset_CombineAtlasSize);
		}
		set
		{
			*(FIntPoint*)(NativePtr + __PropertyOffset_CombineAtlasSize) = value;
		}
	}

	public TArray<int> ScalarParameterOffsets
	{
		get
		{
			FastCheckIsValid();
			return _ScalarParameterOffsets ?? (_ScalarParameterOffsets = new TArray<int>(NativePtr + __PropertyOffset_ScalarParameterOffsets, this));
		}
		set
		{
			ScalarParameterOffsets.CopyAssign(value);
		}
	}

	public TArray<int> VectorParameterOffsets
	{
		get
		{
			FastCheckIsValid();
			return _VectorParameterOffsets ?? (_VectorParameterOffsets = new TArray<int>(NativePtr + __PropertyOffset_VectorParameterOffsets, this));
		}
		set
		{
			VectorParameterOffsets.CopyAssign(value);
		}
	}

	public TArray<FVector4> UVScaleOffsetInfos
	{
		get
		{
			FastCheckIsValid();
			return _UVScaleOffsetInfos ?? (_UVScaleOffsetInfos = new TArray<FVector4>(NativePtr + __PropertyOffset_UVScaleOffsetInfos, this));
		}
		set
		{
			UVScaleOffsetInfos.CopyAssign(value);
		}
	}

	public unsafe ulong UsageFlagWarnings
	{
		get
		{
			return *(ulong*)(NativePtr + __PropertyOffset_UsageFlagWarnings);
		}
		set
		{
			*(ulong*)(NativePtr + __PropertyOffset_UsageFlagWarnings) = value;
		}
	}

	public TArray<UObject> CachedReferencedTextures
	{
		get
		{
			FastCheckIsValid();
			return _CachedReferencedTextures ?? (_CachedReferencedTextures = new TArray<UObject>(NativePtr + __PropertyOffset_CachedReferencedTextures, this));
		}
		set
		{
			CachedReferencedTextures.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMaterialInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialInstance");
	}

	protected UMaterialInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMaterialInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
