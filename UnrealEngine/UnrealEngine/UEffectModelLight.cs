#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelLight")]
[UnrealStructLayout(2128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2128)]
public class UEffectModelLight : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelLight";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Intensity;

	private FKuroCurveFloat? _Intensity;

	internal static int __PropertyOffset_Color;

	private FKuroCurveLinearColor? _Color;

	internal static int __PropertyOffset_Radius;

	private FKuroCurveFloat? _Radius;

	internal static int __PropertyOffset_FalloffExponent;

	private FKuroCurveFloat? _FalloffExponent;

	internal static int __PropertyOffset_bUseSpotLight;

	internal static int __PropertyOffset_InnerConeAngle;

	private FKuroCurveFloat? _InnerConeAngle;

	internal static int __PropertyOffset_OuterConeAngle;

	private FKuroCurveFloat? _OuterConeAngle;

	internal static int __PropertyOffset_bUseAsVolumetricLight;

	internal static int __PropertyOffset_LightQualityType;

	internal static int __PropertyOffset_SourceRadius;

	internal static int __PropertyOffset_SoftSourceRadius;

	internal static int __PropertyOffset_SourceLength;

	internal static int __PropertyOffset_AllowAnyRadius;

	internal static int __PropertyOffset_CharacterLightAlpha;

	private FKuroCurveFloat? _CharacterLightAlpha;

	internal static int __PropertyOffset_CharacterFalloffExponent;

	internal static int __PropertyOffset_CharacterBlendAtten;

	internal static int __PropertyOffset_CharacterBlendIntensity;

	internal static int __PropertyOffset_CharacterPriority;

	internal static int __PropertyOffset_CharacterIntensity;

	internal static int __PropertyOffset_CharacterColor;

	internal static int __PropertyOffset_CharacterShadowIntensity;

	internal static int __PropertyOffset_CharacterRealTimeShadowIntensity;

	internal static int __PropertyOffset_CharacterDesaturationIntensity;

	internal static int __PropertyOffset_CharacterHardIntensity;

	internal static int __PropertyOffset_CharacterHardColor;

	internal static int __PropertyOffset_CharacterHardShadowColor;

	internal static int __PropertyOffset_CharacterHardBlend;

	internal static int __PropertyOffset_bCastShadowPc;

	internal static int __PropertyOffset_DriveEffectByWeatherCustomDataName;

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

	public FKuroCurveFloat Intensity
	{
		get
		{
			FastCheckIsValid();
			return _Intensity ?? (_Intensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_Intensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_Intensity, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor Color
	{
		get
		{
			FastCheckIsValid();
			return _Color ?? (_Color = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_Color, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_Color, value.NativePtr);
		}
	}

	public FKuroCurveFloat Radius
	{
		get
		{
			FastCheckIsValid();
			return _Radius ?? (_Radius = new FKuroCurveFloat(NativePtr + __PropertyOffset_Radius, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_Radius, value.NativePtr);
		}
	}

	public FKuroCurveFloat FalloffExponent
	{
		get
		{
			FastCheckIsValid();
			return _FalloffExponent ?? (_FalloffExponent = new FKuroCurveFloat(NativePtr + __PropertyOffset_FalloffExponent, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FalloffExponent, value.NativePtr);
		}
	}

	public unsafe bool bUseSpotLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseSpotLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseSpotLight) = value;
		}
	}

	public FKuroCurveFloat InnerConeAngle
	{
		get
		{
			FastCheckIsValid();
			return _InnerConeAngle ?? (_InnerConeAngle = new FKuroCurveFloat(NativePtr + __PropertyOffset_InnerConeAngle, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_InnerConeAngle, value.NativePtr);
		}
	}

	public FKuroCurveFloat OuterConeAngle
	{
		get
		{
			FastCheckIsValid();
			return _OuterConeAngle ?? (_OuterConeAngle = new FKuroCurveFloat(NativePtr + __PropertyOffset_OuterConeAngle, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_OuterConeAngle, value.NativePtr);
		}
	}

	public unsafe bool bUseAsVolumetricLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAsVolumetricLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAsVolumetricLight) = value;
		}
	}

	public unsafe TEnumAsByte<ELightQualityType> LightQualityType
	{
		get
		{
			return *(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightQualityType);
		}
		set
		{
			*(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightQualityType) = value;
		}
	}

	public unsafe float SourceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceRadius) = value;
		}
	}

	public unsafe float SoftSourceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoftSourceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoftSourceRadius) = value;
		}
	}

	public unsafe float SourceLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceLength) = value;
		}
	}

	public unsafe bool AllowAnyRadius
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AllowAnyRadius);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AllowAnyRadius) = value;
		}
	}

	public FKuroCurveFloat CharacterLightAlpha
	{
		get
		{
			FastCheckIsValid();
			return _CharacterLightAlpha ?? (_CharacterLightAlpha = new FKuroCurveFloat(NativePtr + __PropertyOffset_CharacterLightAlpha, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_CharacterLightAlpha, value.NativePtr);
		}
	}

	public unsafe float CharacterFalloffExponent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterFalloffExponent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterFalloffExponent) = value;
		}
	}

	public unsafe float CharacterBlendAtten
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterBlendAtten);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterBlendAtten) = value;
		}
	}

	public unsafe float CharacterBlendIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterBlendIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterBlendIntensity) = value;
		}
	}

	public unsafe int CharacterPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CharacterPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CharacterPriority) = value;
		}
	}

	public unsafe float CharacterIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterIntensity) = value;
		}
	}

	public unsafe FLinearColor CharacterColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_CharacterColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_CharacterColor) = value;
		}
	}

	public unsafe float CharacterShadowIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterShadowIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterShadowIntensity) = value;
		}
	}

	public unsafe float CharacterRealTimeShadowIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterRealTimeShadowIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterRealTimeShadowIntensity) = value;
		}
	}

	public unsafe float CharacterDesaturationIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterDesaturationIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterDesaturationIntensity) = value;
		}
	}

	public unsafe float CharacterHardIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterHardIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterHardIntensity) = value;
		}
	}

	public unsafe FLinearColor CharacterHardColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_CharacterHardColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_CharacterHardColor) = value;
		}
	}

	public unsafe FLinearColor CharacterHardShadowColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_CharacterHardShadowColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_CharacterHardShadowColor) = value;
		}
	}

	public unsafe float CharacterHardBlend
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterHardBlend);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterHardBlend) = value;
		}
	}

	public unsafe bool bCastShadowPc
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCastShadowPc);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCastShadowPc) = value;
		}
	}

	public unsafe FName DriveEffectByWeatherCustomDataName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_DriveEffectByWeatherCustomDataName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_DriveEffectByWeatherCustomDataName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelLight()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelLight(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelLight()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelLight");
	}

	protected UEffectModelLight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
