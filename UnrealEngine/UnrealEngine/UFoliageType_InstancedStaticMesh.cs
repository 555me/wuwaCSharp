#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Foliage.FoliageType_InstancedStaticMesh")]
[UnrealStructLayout(2504, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2504)]
public class UFoliageType_InstancedStaticMesh : UFoliageType, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Foliage.FoliageType_InstancedStaticMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_OverrideMaterials;

	private TArray<UMaterialInterface>? _OverrideMaterials;

	public unsafe UStaticMesh? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Mesh), value);
		}
	}

	public TArray<UMaterialInterface> OverrideMaterials
	{
		get
		{
			FastCheckIsValid();
			return _OverrideMaterials ?? (_OverrideMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_OverrideMaterials, this));
		}
		set
		{
			OverrideMaterials.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UFoliageType_InstancedStaticMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UFoliageType_InstancedStaticMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UFoliageType_InstancedStaticMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Foliage.FoliageType_InstancedStaticMesh");
	}

	protected UFoliageType_InstancedStaticMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
