#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleAsset")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroDestructibleAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WholeStaticMesh;

	internal static int __PropertyOffset_StaticMeshMaterialOverrides;

	private TArray<UMaterialInterface>? _StaticMeshMaterialOverrides;

	internal static int __PropertyOffset_SkeletalMeshForRender;

	internal static int __PropertyOffset_SkeletalMeshMaterialOverrides;

	private TArray<UMaterialInterface>? _SkeletalMeshMaterialOverrides;

	public unsafe UStaticMesh? WholeStaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_WholeStaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WholeStaticMesh), value);
		}
	}

	public TArray<UMaterialInterface> StaticMeshMaterialOverrides
	{
		get
		{
			FastCheckIsValid();
			return _StaticMeshMaterialOverrides ?? (_StaticMeshMaterialOverrides = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_StaticMeshMaterialOverrides, this));
		}
		set
		{
			StaticMeshMaterialOverrides.CopyAssign(value);
		}
	}

	public unsafe USkeletalMesh? SkeletalMeshForRender
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_SkeletalMeshForRender));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletalMeshForRender), value);
		}
	}

	public TArray<UMaterialInterface> SkeletalMeshMaterialOverrides
	{
		get
		{
			FastCheckIsValid();
			return _SkeletalMeshMaterialOverrides ?? (_SkeletalMeshMaterialOverrides = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_SkeletalMeshMaterialOverrides, this));
		}
		set
		{
			SkeletalMeshMaterialOverrides.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDestructibleAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDestructibleAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroDestructibleAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleAsset");
	}

	protected UKuroDestructibleAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
