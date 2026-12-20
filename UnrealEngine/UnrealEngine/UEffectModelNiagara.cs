#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelNiagara")]
[UnrealStructLayout(2640, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2640)]
public class UEffectModelNiagara : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelNiagara";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_NiagaraRef;

	internal static int __PropertyOffset_FloatParameters;

	private TMap<FName, FKuroCurveFloat>? _FloatParameters;

	internal static int __PropertyOffset_ColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParameters;

	internal static int __PropertyOffset_VectorParameters;

	private TMap<FName, FKuroCurveVector>? _VectorParameters;

	internal static int __PropertyOffset_ObjectParameters;

	private TMap<FName, UObject>? _ObjectParameters;

	internal static int __PropertyOffset_DeactivateOnStop;

	internal static int __PropertyOffset_ReceiveDecal;

	internal static int __PropertyOffset_bRenderCustomDepth;

	internal static int __PropertyOffset_CustomDepthStencilValue;

	internal static int __PropertyOffset_bRenderMobileSceneCustomDepth;

	internal static int __PropertyOffset_MobileSceneCustomDepthStencilValue;

	internal static int __PropertyOffset_TranslucencySortPriority;

	internal static int __PropertyOffset_bCastShadow;

	internal static int __PropertyOffset_bForceCSMShadow;

	internal static int __PropertyOffset_bForceRenderInBurst;

	internal static int __PropertyOffset_IgnoreMobileSimulationOptimize;

	internal static int __PropertyOffset_GlobalScale;

	private FKuroCurveFloat? _GlobalScale;

	internal static int __PropertyOffset_GlobalColor;

	private FKuroCurveLinearColor? _GlobalColor;

	internal static int __PropertyOffset_GlobalAlpha;

	private FKuroCurveFloat? _GlobalAlpha;

	internal static int __PropertyOffset_bBodyOpacityUseGlobalAlpha;

	internal static int __PropertyOffset_bPointCloudNiagara;

	internal static int __PropertyOffset_bScreenNiagara;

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

	public unsafe UNiagaraSystem? NiagaraRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_NiagaraRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraRef), value);
		}
	}

	public TMap<FName, FKuroCurveFloat> FloatParameters
	{
		get
		{
			FastCheckIsValid();
			return _FloatParameters ?? (_FloatParameters = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_FloatParameters, this));
		}
		set
		{
			FloatParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> ColorParameters
	{
		get
		{
			FastCheckIsValid();
			return _ColorParameters ?? (_ColorParameters = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_ColorParameters, this));
		}
		set
		{
			ColorParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveVector> VectorParameters
	{
		get
		{
			FastCheckIsValid();
			return _VectorParameters ?? (_VectorParameters = new TMap<FName, FKuroCurveVector>(NativePtr + __PropertyOffset_VectorParameters, this));
		}
		set
		{
			VectorParameters.CopyAssign(value);
		}
	}

	public TMap<FName, UObject> ObjectParameters
	{
		get
		{
			FastCheckIsValid();
			return _ObjectParameters ?? (_ObjectParameters = new TMap<FName, UObject>(NativePtr + __PropertyOffset_ObjectParameters, this));
		}
		set
		{
			ObjectParameters.CopyAssign(value);
		}
	}

	public unsafe bool DeactivateOnStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DeactivateOnStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DeactivateOnStop) = value;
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

	public unsafe bool bRenderCustomDepth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderCustomDepth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderCustomDepth) = value;
		}
	}

	public unsafe int CustomDepthStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue) = value;
		}
	}

	public unsafe bool bRenderMobileSceneCustomDepth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderMobileSceneCustomDepth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderMobileSceneCustomDepth) = value;
		}
	}

	public unsafe int MobileSceneCustomDepthStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MobileSceneCustomDepthStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MobileSceneCustomDepthStencilValue) = value;
		}
	}

	public unsafe int TranslucencySortPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority) = value;
		}
	}

	public unsafe bool bCastShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCastShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCastShadow) = value;
		}
	}

	public unsafe bool bForceCSMShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceCSMShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceCSMShadow) = value;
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

	public unsafe bool IgnoreMobileSimulationOptimize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreMobileSimulationOptimize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreMobileSimulationOptimize) = value;
		}
	}

	public FKuroCurveFloat GlobalScale
	{
		get
		{
			FastCheckIsValid();
			return _GlobalScale ?? (_GlobalScale = new FKuroCurveFloat(NativePtr + __PropertyOffset_GlobalScale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GlobalScale, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor GlobalColor
	{
		get
		{
			FastCheckIsValid();
			return _GlobalColor ?? (_GlobalColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_GlobalColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_GlobalColor, value.NativePtr);
		}
	}

	public FKuroCurveFloat GlobalAlpha
	{
		get
		{
			FastCheckIsValid();
			return _GlobalAlpha ?? (_GlobalAlpha = new FKuroCurveFloat(NativePtr + __PropertyOffset_GlobalAlpha, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GlobalAlpha, value.NativePtr);
		}
	}

	public unsafe bool bBodyOpacityUseGlobalAlpha
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBodyOpacityUseGlobalAlpha);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBodyOpacityUseGlobalAlpha) = value;
		}
	}

	public unsafe bool bPointCloudNiagara
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPointCloudNiagara);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPointCloudNiagara) = value;
		}
	}

	public unsafe bool bScreenNiagara
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bScreenNiagara);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bScreenNiagara) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelNiagara()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelNiagara(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelNiagara()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelNiagara");
	}

	protected UEffectModelNiagara(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
