using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.SunLensFlareConfig")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class USunLensFlareConfig : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.SunLensFlareConfig";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StaticMeshGhost;

	internal static int __PropertyOffset_MaterialGhost;

	internal static int __PropertyOffset_StaticMeshHalo;

	internal static int __PropertyOffset_MaterialHalo;

	internal static int __PropertyOffset_StaticMeshGlare;

	internal static int __PropertyOffset_MaterialGlare;

	public unsafe UStaticMesh? StaticMeshGhost
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMeshGhost));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMeshGhost), value);
		}
	}

	public unsafe UMaterialInterface? MaterialGhost
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaterialGhost));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialGhost), value);
		}
	}

	public unsafe UStaticMesh? StaticMeshHalo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMeshHalo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMeshHalo), value);
		}
	}

	public unsafe UMaterialInterface? MaterialHalo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaterialHalo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialHalo), value);
		}
	}

	public unsafe UStaticMesh? StaticMeshGlare
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMeshGlare));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMeshGlare), value);
		}
	}

	public unsafe UMaterialInterface? MaterialGlare
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaterialGlare));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialGlare), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USunLensFlareConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USunLensFlareConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USunLensFlareConfig()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.SunLensFlareConfig");
	}

	protected USunLensFlareConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
