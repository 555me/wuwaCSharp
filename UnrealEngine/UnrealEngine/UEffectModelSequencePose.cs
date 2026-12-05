#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelSequencePose")]
[UnrealStructLayout(400, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UEffectModelSequencePose : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelSequencePose";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SequenceTimeRange;

	internal static int __PropertyOffset_DefaultMaterialToUse;

	internal static int __PropertyOffset_bIncludeOutline;

	internal static int __PropertyOffset_bAutoSetCharacterTexture;

	internal static int __PropertyOffset_ExtraMaterialsToUse;

	private TMap<string, UMaterialInterface>? _ExtraMaterialsToUse;

	internal static int __PropertyOffset_FloatParametersCurve;

	private TMap<FName, FKuroCurveFloat>? _FloatParametersCurve;

	internal static int __PropertyOffset_ColorParametersCurve;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParametersCurve;

	internal static int __PropertyOffset_MaxPose;

	public unsafe float SequenceTimeRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SequenceTimeRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SequenceTimeRange) = value;
		}
	}

	public unsafe UMaterialInterface? DefaultMaterialToUse
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_DefaultMaterialToUse));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultMaterialToUse), value);
		}
	}

	public unsafe bool bIncludeOutline
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeOutline);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeOutline) = value;
		}
	}

	public unsafe bool bAutoSetCharacterTexture
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoSetCharacterTexture);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoSetCharacterTexture) = value;
		}
	}

	public TMap<string, UMaterialInterface> ExtraMaterialsToUse
	{
		get
		{
			FastCheckIsValid();
			return _ExtraMaterialsToUse ?? (_ExtraMaterialsToUse = new TMap<string, UMaterialInterface>(NativePtr + __PropertyOffset_ExtraMaterialsToUse, this));
		}
		set
		{
			ExtraMaterialsToUse.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveFloat> FloatParametersCurve
	{
		get
		{
			FastCheckIsValid();
			return _FloatParametersCurve ?? (_FloatParametersCurve = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_FloatParametersCurve, this));
		}
		set
		{
			FloatParametersCurve.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> ColorParametersCurve
	{
		get
		{
			FastCheckIsValid();
			return _ColorParametersCurve ?? (_ColorParametersCurve = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_ColorParametersCurve, this));
		}
		set
		{
			ColorParametersCurve.CopyAssign(value);
		}
	}

	public unsafe int MaxPose
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxPose);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxPose) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelSequencePose()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelSequencePose(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelSequencePose()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelSequencePose");
	}

	protected UEffectModelSequencePose(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
