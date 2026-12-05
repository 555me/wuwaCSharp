#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelTrail")]
[UnrealStructLayout(720, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 720)]
public class UEffectModelTrail : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelTrail";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AttachToBones;

	internal static int __PropertyOffset_AttachBoneNames;

	private TArray<FName>? _AttachBoneNames;

	internal static int __PropertyOffset_RelativeLocations;

	private TArray<FVector>? _RelativeLocations;

	internal static int __PropertyOffset_LocationsCurve;

	private TMap<int, FKuroCurveVector>? _LocationsCurve;

	internal static int __PropertyOffset_Material;

	internal static int __PropertyOffset_UnitLength;

	internal static int __PropertyOffset_DissipateSpeed;

	private FKuroCurveFloat? _DissipateSpeed;

	internal static int __PropertyOffset_Alpha;

	private FKuroCurveFloat? _Alpha;

	internal static int __PropertyOffset_FloatParameters;

	private TMap<FName, FKuroCurveFloat>? _FloatParameters;

	internal static int __PropertyOffset_ColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParameters;

	internal static int __PropertyOffset_DestroyAtOnce;

	internal static int __PropertyOffset_DissipateSpeedAfterDead;

	public unsafe bool AttachToBones
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachToBones);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachToBones) = value;
		}
	}

	public TArray<FName> AttachBoneNames
	{
		get
		{
			FastCheckIsValid();
			return _AttachBoneNames ?? (_AttachBoneNames = new TArray<FName>(NativePtr + __PropertyOffset_AttachBoneNames, this));
		}
		set
		{
			AttachBoneNames.CopyAssign(value);
		}
	}

	public TArray<FVector> RelativeLocations
	{
		get
		{
			FastCheckIsValid();
			return _RelativeLocations ?? (_RelativeLocations = new TArray<FVector>(NativePtr + __PropertyOffset_RelativeLocations, this));
		}
		set
		{
			RelativeLocations.CopyAssign(value);
		}
	}

	public TMap<int, FKuroCurveVector> LocationsCurve
	{
		get
		{
			FastCheckIsValid();
			return _LocationsCurve ?? (_LocationsCurve = new TMap<int, FKuroCurveVector>(NativePtr + __PropertyOffset_LocationsCurve, this));
		}
		set
		{
			LocationsCurve.CopyAssign(value);
		}
	}

	public unsafe UMaterialInstance? Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(NativePtr + __PropertyOffset_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Material), value);
		}
	}

	public unsafe float UnitLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UnitLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UnitLength) = value;
		}
	}

	public FKuroCurveFloat DissipateSpeed
	{
		get
		{
			FastCheckIsValid();
			return _DissipateSpeed ?? (_DissipateSpeed = new FKuroCurveFloat(NativePtr + __PropertyOffset_DissipateSpeed, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_DissipateSpeed, value.NativePtr);
		}
	}

	public FKuroCurveFloat Alpha
	{
		get
		{
			FastCheckIsValid();
			return _Alpha ?? (_Alpha = new FKuroCurveFloat(NativePtr + __PropertyOffset_Alpha, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_Alpha, value.NativePtr);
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

	public unsafe bool DestroyAtOnce
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DestroyAtOnce);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DestroyAtOnce) = value;
		}
	}

	public unsafe float DissipateSpeedAfterDead
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DissipateSpeedAfterDead);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DissipateSpeedAfterDead) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelTrail()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelTrail(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelTrail()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelTrail");
	}

	protected UEffectModelTrail(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
