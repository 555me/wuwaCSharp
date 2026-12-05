#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.SpineSkeletonRendererComponent")]
[UnrealStructLayout(2496, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2496)]
public class USpineSkeletonRendererComponent : UProceduralMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.SpineSkeletonRendererComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NormalBlendMaterial;

	internal static int __PropertyOffset_AdditiveBlendMaterial;

	internal static int __PropertyOffset_MultiplyBlendMaterial;

	internal static int __PropertyOffset_ScreenBlendMaterial;

	internal static int __PropertyOffset_atlasNormalBlendMaterials;

	private TArray<UMaterialInstanceDynamic>? _atlasNormalBlendMaterials;

	internal static int __PropertyOffset_atlasAdditiveBlendMaterials;

	private TArray<UMaterialInstanceDynamic>? _atlasAdditiveBlendMaterials;

	internal static int __PropertyOffset_atlasMultiplyBlendMaterials;

	private TArray<UMaterialInstanceDynamic>? _atlasMultiplyBlendMaterials;

	internal static int __PropertyOffset_atlasScreenBlendMaterials;

	private TArray<UMaterialInstanceDynamic>? _atlasScreenBlendMaterials;

	internal static int __PropertyOffset_DepthOffset;

	internal static int __PropertyOffset_TextureParameterName;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_bCreateCollision;

	internal static int __PropertyOffset_vertices;

	private TArray<FVector>? _vertices;

	internal static int __PropertyOffset_indices;

	private TArray<int>? _indices;

	internal static int __PropertyOffset_normals;

	private TArray<FVector>? _normals;

	internal static int __PropertyOffset_uvs;

	private TArray<FVector2D>? _uvs;

	internal static int __PropertyOffset_colors;

	private TArray<FColor>? _colors;

	internal static int __PropertyOffset_bNeedParallelUpdate;

	public unsafe UMaterialInterface? NormalBlendMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_NormalBlendMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NormalBlendMaterial), value);
		}
	}

	public unsafe UMaterialInterface? AdditiveBlendMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_AdditiveBlendMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AdditiveBlendMaterial), value);
		}
	}

	public unsafe UMaterialInterface? MultiplyBlendMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MultiplyBlendMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MultiplyBlendMaterial), value);
		}
	}

	public unsafe UMaterialInterface? ScreenBlendMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_ScreenBlendMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ScreenBlendMaterial), value);
		}
	}

	public TArray<UMaterialInstanceDynamic> atlasNormalBlendMaterials
	{
		get
		{
			FastCheckIsValid();
			return _atlasNormalBlendMaterials ?? (_atlasNormalBlendMaterials = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_atlasNormalBlendMaterials, this));
		}
		set
		{
			atlasNormalBlendMaterials.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> atlasAdditiveBlendMaterials
	{
		get
		{
			FastCheckIsValid();
			return _atlasAdditiveBlendMaterials ?? (_atlasAdditiveBlendMaterials = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_atlasAdditiveBlendMaterials, this));
		}
		set
		{
			atlasAdditiveBlendMaterials.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> atlasMultiplyBlendMaterials
	{
		get
		{
			FastCheckIsValid();
			return _atlasMultiplyBlendMaterials ?? (_atlasMultiplyBlendMaterials = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_atlasMultiplyBlendMaterials, this));
		}
		set
		{
			atlasMultiplyBlendMaterials.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> atlasScreenBlendMaterials
	{
		get
		{
			FastCheckIsValid();
			return _atlasScreenBlendMaterials ?? (_atlasScreenBlendMaterials = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_atlasScreenBlendMaterials, this));
		}
		set
		{
			atlasScreenBlendMaterials.CopyAssign(value);
		}
	}

	public unsafe float DepthOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DepthOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DepthOffset) = value;
		}
	}

	public unsafe FName TextureParameterName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_TextureParameterName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_TextureParameterName) = value;
		}
	}

	public unsafe FLinearColor Color
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_Color);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_Color) = value;
		}
	}

	public unsafe bool bCreateCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCreateCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCreateCollision) = value;
		}
	}

	public TArray<FVector> vertices
	{
		get
		{
			FastCheckIsValid();
			return _vertices ?? (_vertices = new TArray<FVector>(NativePtr + __PropertyOffset_vertices, this));
		}
		set
		{
			vertices.CopyAssign(value);
		}
	}

	public TArray<int> indices
	{
		get
		{
			FastCheckIsValid();
			return _indices ?? (_indices = new TArray<int>(NativePtr + __PropertyOffset_indices, this));
		}
		set
		{
			indices.CopyAssign(value);
		}
	}

	public TArray<FVector> normals
	{
		get
		{
			FastCheckIsValid();
			return _normals ?? (_normals = new TArray<FVector>(NativePtr + __PropertyOffset_normals, this));
		}
		set
		{
			normals.CopyAssign(value);
		}
	}

	public TArray<FVector2D> uvs
	{
		get
		{
			FastCheckIsValid();
			return _uvs ?? (_uvs = new TArray<FVector2D>(NativePtr + __PropertyOffset_uvs, this));
		}
		set
		{
			uvs.CopyAssign(value);
		}
	}

	public TArray<FColor> colors
	{
		get
		{
			FastCheckIsValid();
			return _colors ?? (_colors = new TArray<FColor>(NativePtr + __PropertyOffset_colors, this));
		}
		set
		{
			colors.CopyAssign(value);
		}
	}

	public unsafe bool bNeedParallelUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNeedParallelUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNeedParallelUpdate) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpineSkeletonRendererComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpineSkeletonRendererComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USpineSkeletonRendererComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.SpineSkeletonRendererComponent");
	}

	protected USpineSkeletonRendererComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
