#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelDecal")]
[UnrealStructLayout(1608, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1608)]
public class UEffectModelDecal : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelDecal";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DecalMaterialRef;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_SortOrder;

	internal static int __PropertyOffset_ZfadingFactor;

	internal static int __PropertyOffset_ZfadingPower;

	internal static int __PropertyOffset_bUseGameBudgetVisibilityProxy;

	internal static int __PropertyOffset_ForceRenderScene;

	internal static int __PropertyOffset_ForceRenderCharactor;

	internal static int __PropertyOffset_MaterialFloatParameters;

	private TMap<FName, FKuroCurveFloat>? _MaterialFloatParameters;

	internal static int __PropertyOffset_MaterialColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _MaterialColorParameters;

	public unsafe UMaterialInterface? DecalMaterialRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_DecalMaterialRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DecalMaterialRef), value);
		}
	}

	public FKuroCurveVector Location
	{
		get
		{
			FastCheckIsValid();
			return _Location ?? (_Location = new FKuroCurveVector(NativePtr + __PropertyOffset_Location, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Location, value.NativePtr);
		}
	}

	public FKuroCurveVector Rotation
	{
		get
		{
			FastCheckIsValid();
			return _Rotation ?? (_Rotation = new FKuroCurveVector(NativePtr + __PropertyOffset_Rotation, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Rotation, value.NativePtr);
		}
	}

	public FKuroCurveVector Scale
	{
		get
		{
			FastCheckIsValid();
			return _Scale ?? (_Scale = new FKuroCurveVector(NativePtr + __PropertyOffset_Scale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Scale, value.NativePtr);
		}
	}

	public unsafe int SortOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SortOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SortOrder) = value;
		}
	}

	public unsafe float ZfadingFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ZfadingFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ZfadingFactor) = value;
		}
	}

	public unsafe float ZfadingPower
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ZfadingPower);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ZfadingPower) = value;
		}
	}

	public unsafe bool bUseGameBudgetVisibilityProxy
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseGameBudgetVisibilityProxy);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseGameBudgetVisibilityProxy) = value;
		}
	}

	public unsafe bool ForceRenderScene
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceRenderScene);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceRenderScene) = value;
		}
	}

	public unsafe bool ForceRenderCharactor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceRenderCharactor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceRenderCharactor) = value;
		}
	}

	public TMap<FName, FKuroCurveFloat> MaterialFloatParameters
	{
		get
		{
			FastCheckIsValid();
			return _MaterialFloatParameters ?? (_MaterialFloatParameters = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_MaterialFloatParameters, this));
		}
		set
		{
			MaterialFloatParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> MaterialColorParameters
	{
		get
		{
			FastCheckIsValid();
			return _MaterialColorParameters ?? (_MaterialColorParameters = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_MaterialColorParameters, this));
		}
		set
		{
			MaterialColorParameters.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelDecal()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelDecal(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelDecal()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelDecal");
	}

	protected UEffectModelDecal(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
