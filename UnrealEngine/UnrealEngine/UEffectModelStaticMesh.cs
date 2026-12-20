#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelStaticMesh")]
[UnrealStructLayout(1648, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1648)]
public class UEffectModelStaticMesh : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelStaticMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_StaticMeshRef;

	internal static int __PropertyOffset_UseMultipleMaterialSlots;

	internal static int __PropertyOffset_MaterialOverrideRef;

	internal static int __PropertyOffset_MaterialOverrideArrayRef;

	private TArray<UMaterialInstance>? _MaterialOverrideArrayRef;

	internal static int __PropertyOffset_MaterialFloatParameters;

	private TMap<FName, FKuroCurveFloat>? _MaterialFloatParameters;

	internal static int __PropertyOffset_MaterialColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _MaterialColorParameters;

	internal static int __PropertyOffset_ReceiveDecal;

	internal static int __PropertyOffset_EnableCollision;

	internal static int __PropertyOffset_CastShadow;

	internal static int __PropertyOffset_TranslucencySortPriority;

	internal static int __PropertyOffset_EnableScreenSizeCullRatioOverride;

	internal static int __PropertyOffset_ScreenSizeCullRatio;

	internal static int __PropertyOffset_AcceptExternalNiagaraParameter;

	internal static int __PropertyOffset_bForceRenderInBurst;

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

	public unsafe UStaticMesh? StaticMeshRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMeshRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMeshRef), value);
		}
	}

	public unsafe bool UseMultipleMaterialSlots
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseMultipleMaterialSlots);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseMultipleMaterialSlots) = value;
		}
	}

	public unsafe UMaterialInstance? MaterialOverrideRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(NativePtr + __PropertyOffset_MaterialOverrideRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialOverrideRef), value);
		}
	}

	public TArray<UMaterialInstance> MaterialOverrideArrayRef
	{
		get
		{
			FastCheckIsValid();
			return _MaterialOverrideArrayRef ?? (_MaterialOverrideArrayRef = new TArray<UMaterialInstance>(NativePtr + __PropertyOffset_MaterialOverrideArrayRef, this));
		}
		set
		{
			MaterialOverrideArrayRef.CopyAssign(value);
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

	public unsafe bool ReceiveDecal
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ReceiveDecal);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ReceiveDecal) = value;
		}
	}

	public unsafe bool EnableCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableCollision) = value;
		}
	}

	public unsafe bool CastShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CastShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CastShadow) = value;
		}
	}

	public unsafe float TranslucencySortPriority
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucencySortPriority);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucencySortPriority) = value;
		}
	}

	public unsafe bool EnableScreenSizeCullRatioOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableScreenSizeCullRatioOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableScreenSizeCullRatioOverride) = value;
		}
	}

	public unsafe float ScreenSizeCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio) = value;
		}
	}

	public unsafe bool AcceptExternalNiagaraParameter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AcceptExternalNiagaraParameter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AcceptExternalNiagaraParameter) = value;
		}
	}

	public unsafe bool bForceRenderInBurst
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceRenderInBurst);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceRenderInBurst) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelStaticMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelStaticMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelStaticMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelStaticMesh");
	}

	protected UEffectModelStaticMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
