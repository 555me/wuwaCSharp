#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelPostProcess")]
[UnrealStructLayout(29392, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 29392)]
public class UEffectModelPostProcess : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelPostProcess";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_EnableVolume;

	internal static int __PropertyOffset_VolumeRadius;

	internal static int __PropertyOffset_VolumeHardness;

	internal static int __PropertyOffset_UseVolumeHardnessCurve;

	internal static int __PropertyOffset_VolumeHardnessCurve;

	private FKuroCurveFloat? _VolumeHardnessCurve;

	internal static int __PropertyOffset_WeatherPriority;

	internal static int __PropertyOffset_VisibleForProtoPlayer;

	internal static int __PropertyOffset_OverrideTOD;

	internal static int __PropertyOffset_StopWhenActorHidden;

	internal static int __PropertyOffset_bEnablePostprocessMaterial;

	internal static int __PropertyOffset_PostprocessMaterial;

	internal static int __PropertyOffset_PostprocessMaterialQualityArray;

	private TArray<UMaterialInterface>? _PostprocessMaterialQualityArray;

	internal static int __PropertyOffset_PostprocessMaterialQualityArrayMobile;

	private TArray<UMaterialInterface>? _PostprocessMaterialQualityArrayMobile;

	internal static int __PropertyOffset_PostprocessMaterialFloatParameters;

	private TMap<FName, FKuroCurveFloat>? _PostprocessMaterialFloatParameters;

	internal static int __PropertyOffset_PostprocessMaterialColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _PostprocessMaterialColorParameters;

	internal static int __PropertyOffset_BlurIntensityOverride;

	internal static int __PropertyOffset_BlurIntensity;

	private FKuroCurveFloat? _BlurIntensity;

	internal static int __PropertyOffset_UseWorldPosition;

	internal static int __PropertyOffset_ScreenPosition;

	internal static int __PropertyOffset_RadialBlurRadius;

	private FKuroCurveFloat? _RadialBlurRadius;

	internal static int __PropertyOffset_RadialBlurHardness;

	private FKuroCurveFloat? _RadialBlurHardness;

	internal static int __PropertyOffset_RadialBlurMask;

	internal static int __PropertyOffset_RadialBlurMaskScale;

	internal static int __PropertyOffset_RadialBlurMaskScaleOffset;

	private FKuroCurveLinearColor? _RadialBlurMaskScaleOffset;

	internal static int __PropertyOffset_MainLightIntensityOverride;

	internal static int __PropertyOffset_MainLightIntensity;

	private FKuroCurveFloat? _MainLightIntensity;

	internal static int __PropertyOffset_MainLightColorOverride;

	internal static int __PropertyOffset_MainLightColor;

	private FKuroCurveLinearColor? _MainLightColor;

	internal static int __PropertyOffset_SkyLightIntensityOverride;

	internal static int __PropertyOffset_SkyLightIntensity;

	private FKuroCurveFloat? _SkyLightIntensity;

	internal static int __PropertyOffset_SkyLightColorOverride;

	internal static int __PropertyOffset_SkyLightColor;

	private FKuroCurveLinearColor? _SkyLightColor;

	internal static int __PropertyOffset_EnableEffectFog;

	internal static int __PropertyOffset_EffectFogSwitch;

	private FKuroCurveFloat? _EffectFogSwitch;

	internal static int __PropertyOffset_KuroEffectFogBlendSceneFogMin;

	private FKuroCurveFloat? _KuroEffectFogBlendSceneFogMin;

	internal static int __PropertyOffset_FogDensityOverride;

	internal static int __PropertyOffset_FogDensity;

	private FKuroCurveFloat? _FogDensity;

	internal static int __PropertyOffset_FogStartDistance;

	private FKuroCurveFloat? _FogStartDistance;

	internal static int __PropertyOffset_FogFalloff;

	internal static int __PropertyOffset_FogMaxOpacity;

	private FKuroCurveFloat? _FogMaxOpacity;

	internal static int __PropertyOffset_FogColorOverride;

	internal static int __PropertyOffset_FogNearColor;

	private FKuroCurveLinearColor? _FogNearColor;

	internal static int __PropertyOffset_FogFarColor;

	private FKuroCurveLinearColor? _FogFarColor;

	internal static int __PropertyOffset_FogNearColorDistance;

	private FKuroCurveFloat? _FogNearColorDistance;

	internal static int __PropertyOffset_FogFarColorDistance;

	private FKuroCurveFloat? _FogFarColorDistance;

	internal static int __PropertyOffset_FogColorRatio;

	internal static int __PropertyOffset_FogDistanceViewOverride;

	internal static int __PropertyOffset_FogFalloffFarSky;

	internal static int __PropertyOffset_FogMixDistance;

	internal static int __PropertyOffset_FogMixWidth;

	internal static int __PropertyOffset_KuroBloomIntensityOverride;

	internal static int __PropertyOffset_KuroBloomIntensity;

	private FKuroCurveFloat? _KuroBloomIntensity;

	internal static int __PropertyOffset_KuroThresholdOverride;

	internal static int __PropertyOffset_KuroThreshold;

	private FKuroCurveFloat? _KuroThreshold;

	internal static int __PropertyOffset_SceneFringeIntensityOverride;

	internal static int __PropertyOffset_SceneFringeIntensity;

	private FKuroCurveFloat? _SceneFringeIntensity;

	internal static int __PropertyOffset_StartOffsetOverride;

	internal static int __PropertyOffset_StartOffset;

	private FKuroCurveFloat? _StartOffset;

	internal static int __PropertyOffset_VignetteIntensityOverride;

	internal static int __PropertyOffset_VignetteIntensity;

	private FKuroCurveFloat? _VignetteIntensity;

	internal static int __PropertyOffset_VignetteHardness;

	private FKuroCurveFloat? _VignetteHardness;

	internal static int __PropertyOffset_VignetteXScale;

	private FKuroCurveFloat? _VignetteXScale;

	internal static int __PropertyOffset_VignetteYScale;

	private FKuroCurveFloat? _VignetteYScale;

	internal static int __PropertyOffset_VignetteXPos;

	private FKuroCurveFloat? _VignetteXPos;

	internal static int __PropertyOffset_VignetteYPos;

	private FKuroCurveFloat? _VignetteYPos;

	internal static int __PropertyOffset_VignetteColor;

	private FKuroCurveLinearColor? _VignetteColor;

	internal static int __PropertyOffset_VignetteGain;

	private FKuroCurveFloat? _VignetteGain;

	internal static int __PropertyOffset_GrainJitterOverride;

	internal static int __PropertyOffset_GrainJitter;

	private FKuroCurveFloat? _GrainJitter;

	internal static int __PropertyOffset_GrainIntensityOverride;

	internal static int __PropertyOffset_GrainIntensity;

	private FKuroCurveFloat? _GrainIntensity;

	internal static int __PropertyOffset_LutIntensityOverride;

	internal static int __PropertyOffset_LutIntensity;

	private FKuroCurveFloat? _LutIntensity;

	internal static int __PropertyOffset_LutTextureOverride;

	internal static int __PropertyOffset_LutTexture;

	internal static int __PropertyOffset_SceneColorTintOverride;

	internal static int __PropertyOffset_SceneColorTint;

	private FKuroCurveLinearColor? _SceneColorTint;

	internal static int __PropertyOffset_SceneColorDesaturateOverride;

	internal static int __PropertyOffset_SceneColorDesaturate;

	private FKuroCurveFloat? _SceneColorDesaturate;

	internal static int __PropertyOffset_TranslucentColorTintOverride;

	internal static int __PropertyOffset_TranslucentColorTint;

	private FKuroCurveLinearColor? _TranslucentColorTint;

	internal static int __PropertyOffset_TranslucentColorDesaturateOverride;

	internal static int __PropertyOffset_TranslucentColorDesaturate;

	private FKuroCurveFloat? _TranslucentColorDesaturate;

	internal static int __PropertyOffset_FightTranslucentNoDesaturateOverride;

	internal static int __PropertyOffset_FightTranslucentNoDesaturate;

	internal static int __PropertyOffset_BlackWhiteFlashIntensityOverride;

	internal static int __PropertyOffset_BlackWhiteFlashIntensity;

	private FKuroCurveFloat? _BlackWhiteFlashIntensity;

	internal static int __PropertyOffset_BlackWhiteFlashFactorOverride;

	internal static int __PropertyOffset_BlackWhiteFlashFactor;

	private FKuroCurveFloat? _BlackWhiteFlashFactor;

	internal static int __PropertyOffset_BlackWhiteFlashThresholdOverride;

	internal static int __PropertyOffset_BlackWhiteFlashThreshold;

	private FKuroCurveFloat? _BlackWhiteFlashThreshold;

	internal static int __PropertyOffset_BlackWhiteFlashBlackAreaColorOverride;

	internal static int __PropertyOffset_BlackWhiteFlashBlackAreaColor;

	private FKuroCurveLinearColor? _BlackWhiteFlashBlackAreaColor;

	internal static int __PropertyOffset_BlackWhiteFlashWhiteAreaColorOverride;

	internal static int __PropertyOffset_BlackWhiteFlashWhiteAreaColor;

	private FKuroCurveLinearColor? _BlackWhiteFlashWhiteAreaColor;

	internal static int __PropertyOffset_GrayGradationOverride;

	internal static int __PropertyOffset_GrayGradationCullTranslucency;

	internal static int __PropertyOffset_GrayGradationUsePlayerLocation;

	internal static int __PropertyOffset_GrayGradationDegree;

	private FKuroCurveFloat? _GrayGradationDegree;

	internal static int __PropertyOffset_GrayGradationLerpWidth;

	private FKuroCurveFloat? _GrayGradationLerpWidth;

	internal static int __PropertyOffset_GrayGradationRampTexture;

	internal static int __PropertyOffset_GrayGradationColorTint;

	private FKuroCurveLinearColor? _GrayGradationColorTint;

	internal static int __PropertyOffset_GrayGradationBlendWeight;

	private FKuroCurveFloat? _GrayGradationBlendWeight;

	internal static int __PropertyOffset_RetroFuturisticOverride;

	internal static int __PropertyOffset_MainCenterMask;

	private FKuroCurveFloat? _MainCenterMask;

	internal static int __PropertyOffset_MainCenterMaskRadius;

	private FKuroCurveFloat? _MainCenterMaskRadius;

	internal static int __PropertyOffset_MainCenterMaskHardness;

	private FKuroCurveFloat? _MainCenterMaskHardness;

	internal static int __PropertyOffset_MainStartDistance;

	private FKuroCurveFloat? _MainStartDistance;

	internal static int __PropertyOffset_MainCharacterIntensity;

	private FKuroCurveFloat? _MainCharacterIntensity;

	internal static int __PropertyOffset_VintageColorIntensity;

	private FKuroCurveFloat? _VintageColorIntensity;

	internal static int __PropertyOffset_VintageColorBlackPoint;

	private FKuroCurveFloat? _VintageColorBlackPoint;

	internal static int __PropertyOffset_VintageColorWhitePoint;

	private FKuroCurveFloat? _VintageColorWhitePoint;

	internal static int __PropertyOffset_VHSLinesColorIntensity;

	private FKuroCurveFloat? _VHSLinesColorIntensity;

	internal static int __PropertyOffset_VHSLinesDistortIntensity;

	private FKuroCurveFloat? _VHSLinesDistortIntensity;

	internal static int __PropertyOffset_VHSEffectIntensity;

	private FKuroCurveFloat? _VHSEffectIntensity;

	internal static int __PropertyOffset_VHSSpecklesIntensity;

	private FKuroCurveFloat? _VHSSpecklesIntensity;

	internal static int __PropertyOffset_VHSSpecklesAmount;

	private FKuroCurveFloat? _VHSSpecklesAmount;

	internal static int __PropertyOffset_VHSSpecklesSize;

	private FKuroCurveFloat? _VHSSpecklesSize;

	internal static int __PropertyOffset_CRTDistortion;

	private FKuroCurveFloat? _CRTDistortion;

	internal static int __PropertyOffset_RetroFuturisticAdvancedOverride;

	internal static int __PropertyOffset_VintageColorCenterMask;

	private FKuroCurveFloat? _VintageColorCenterMask;

	internal static int __PropertyOffset_VintageColorStartDistance;

	private FKuroCurveFloat? _VintageColorStartDistance;

	internal static int __PropertyOffset_VintageColorCharacterIntensity;

	private FKuroCurveFloat? _VintageColorCharacterIntensity;

	internal static int __PropertyOffset_VHSLinesCenterMask;

	private FKuroCurveFloat? _VHSLinesCenterMask;

	internal static int __PropertyOffset_VHSLinesStartDistance;

	private FKuroCurveFloat? _VHSLinesStartDistance;

	internal static int __PropertyOffset_VHSLinesCharacterIntensity;

	private FKuroCurveFloat? _VHSLinesCharacterIntensity;

	internal static int __PropertyOffset_VHSEffectCenterMask;

	private FKuroCurveFloat? _VHSEffectCenterMask;

	internal static int __PropertyOffset_VHSEffectStartDistance;

	private FKuroCurveFloat? _VHSEffectStartDistance;

	internal static int __PropertyOffset_VHSEffectCharacterIntensity;

	private FKuroCurveFloat? _VHSEffectCharacterIntensity;

	internal static int __PropertyOffset_VHSSpecklesCenterMask;

	private FKuroCurveFloat? _VHSSpecklesCenterMask;

	internal static int __PropertyOffset_VHSSpecklesStartDistance;

	private FKuroCurveFloat? _VHSSpecklesStartDistance;

	internal static int __PropertyOffset_VHSSpecklesCharacterIntensity;

	private FKuroCurveFloat? _VHSSpecklesCharacterIntensity;

	internal static int __PropertyOffset_ScreenWaveOverride;

	internal static int __PropertyOffset_UsePolarWavePattern;

	internal static int __PropertyOffset_WavePatternTexture;

	internal static int __PropertyOffset_WavePatternScaleBias;

	private FKuroCurveLinearColor? _WavePatternScaleBias;

	internal static int __PropertyOffset_WaveRadius;

	private FKuroCurveFloat? _WaveRadius;

	internal static int __PropertyOffset_WaveRadiusSmooth;

	private FKuroCurveFloat? _WaveRadiusSmooth;

	internal static int __PropertyOffset_WaveHeight;

	private FKuroCurveFloat? _WaveHeight;

	internal static int __PropertyOffset_WaveHeightSmooth;

	private FKuroCurveFloat? _WaveHeightSmooth;

	internal static int __PropertyOffset_WaveNormalSize;

	private FKuroCurveFloat? _WaveNormalSize;

	internal static int __PropertyOffset_WaveRoughness;

	private FKuroCurveFloat? _WaveRoughness;

	internal static int __PropertyOffset_WaveDissolveTexture;

	internal static int __PropertyOffset_WaveDissolveScaleBias;

	private FKuroCurveLinearColor? _WaveDissolveScaleBias;

	internal static int __PropertyOffset_WaveDissolveProgress;

	private FKuroCurveFloat? _WaveDissolveProgress;

	internal static int __PropertyOffset_WaveDissolveSmooth;

	private FKuroCurveFloat? _WaveDissolveSmooth;

	internal static int __PropertyOffset_WaveColorTexture;

	internal static int __PropertyOffset_WaveColorScaleBias;

	private FKuroCurveLinearColor? _WaveColorScaleBias;

	internal static int __PropertyOffset_WaveColorTextureTint;

	private FKuroCurveLinearColor? _WaveColorTextureTint;

	internal static int __PropertyOffset_WaveAmplitude;

	private FKuroCurveFloat? _WaveAmplitude;

	internal static int __PropertyOffset_AutoExposureOverride;

	internal static int __PropertyOffset_AutoExposureMinBrightness;

	private FKuroCurveFloat? _AutoExposureMinBrightness;

	internal static int __PropertyOffset_AutoExposureMaxBrightness;

	private FKuroCurveFloat? _AutoExposureMaxBrightness;

	internal static int __PropertyOffset_WeatherDataAsset;

	internal static int __PropertyOffset_BurstDissolveOverride;

	internal static int __PropertyOffset_BurstDissolveTexture;

	internal static int __PropertyOffset_BurstDissolveThreshold;

	private FKuroCurveFloat? _BurstDissolveThreshold;

	internal static int __PropertyOffset_BurstDissolveSmooth;

	private FKuroCurveFloat? _BurstDissolveSmooth;

	internal static int __PropertyOffset_BurstClipThreshold;

	private FKuroCurveFloat? _BurstClipThreshold;

	internal static int __PropertyOffset_SkyBoxOverride;

	internal static int __PropertyOffset_ColorGradingOverride;

	internal static int __PropertyOffset_Desaturate;

	private FKuroCurveFloat? _Desaturate;

	internal static int __PropertyOffset_Tint;

	private FKuroCurveLinearColor? _Tint;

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

	public unsafe bool EnableVolume
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableVolume);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableVolume) = value;
		}
	}

	public unsafe float VolumeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumeRadius) = value;
		}
	}

	public unsafe float VolumeHardness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumeHardness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumeHardness) = value;
		}
	}

	public unsafe bool UseVolumeHardnessCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseVolumeHardnessCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseVolumeHardnessCurve) = value;
		}
	}

	public FKuroCurveFloat VolumeHardnessCurve
	{
		get
		{
			FastCheckIsValid();
			return _VolumeHardnessCurve ?? (_VolumeHardnessCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_VolumeHardnessCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VolumeHardnessCurve, value.NativePtr);
		}
	}

	public unsafe float WeatherPriority
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WeatherPriority);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WeatherPriority) = value;
		}
	}

	public unsafe bool VisibleForProtoPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_VisibleForProtoPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_VisibleForProtoPlayer) = value;
		}
	}

	public unsafe bool OverrideTOD
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_OverrideTOD);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_OverrideTOD) = value;
		}
	}

	public unsafe bool StopWhenActorHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_StopWhenActorHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_StopWhenActorHidden) = value;
		}
	}

	public unsafe bool bEnablePostprocessMaterial
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnablePostprocessMaterial);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnablePostprocessMaterial) = value;
		}
	}

	public unsafe UMaterialInterface? PostprocessMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_PostprocessMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PostprocessMaterial), value);
		}
	}

	public TArray<UMaterialInterface> PostprocessMaterialQualityArray
	{
		get
		{
			FastCheckIsValid();
			return _PostprocessMaterialQualityArray ?? (_PostprocessMaterialQualityArray = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_PostprocessMaterialQualityArray, this));
		}
		set
		{
			PostprocessMaterialQualityArray.CopyAssign(value);
		}
	}

	public TArray<UMaterialInterface> PostprocessMaterialQualityArrayMobile
	{
		get
		{
			FastCheckIsValid();
			return _PostprocessMaterialQualityArrayMobile ?? (_PostprocessMaterialQualityArrayMobile = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_PostprocessMaterialQualityArrayMobile, this));
		}
		set
		{
			PostprocessMaterialQualityArrayMobile.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveFloat> PostprocessMaterialFloatParameters
	{
		get
		{
			FastCheckIsValid();
			return _PostprocessMaterialFloatParameters ?? (_PostprocessMaterialFloatParameters = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_PostprocessMaterialFloatParameters, this));
		}
		set
		{
			PostprocessMaterialFloatParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> PostprocessMaterialColorParameters
	{
		get
		{
			FastCheckIsValid();
			return _PostprocessMaterialColorParameters ?? (_PostprocessMaterialColorParameters = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_PostprocessMaterialColorParameters, this));
		}
		set
		{
			PostprocessMaterialColorParameters.CopyAssign(value);
		}
	}

	public unsafe bool BlurIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlurIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlurIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat BlurIntensity
	{
		get
		{
			FastCheckIsValid();
			return _BlurIntensity ?? (_BlurIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_BlurIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BlurIntensity, value.NativePtr);
		}
	}

	public unsafe bool UseWorldPosition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseWorldPosition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseWorldPosition) = value;
		}
	}

	public unsafe FVector2D ScreenPosition
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ScreenPosition);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ScreenPosition) = value;
		}
	}

	public FKuroCurveFloat RadialBlurRadius
	{
		get
		{
			FastCheckIsValid();
			return _RadialBlurRadius ?? (_RadialBlurRadius = new FKuroCurveFloat(NativePtr + __PropertyOffset_RadialBlurRadius, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_RadialBlurRadius, value.NativePtr);
		}
	}

	public FKuroCurveFloat RadialBlurHardness
	{
		get
		{
			FastCheckIsValid();
			return _RadialBlurHardness ?? (_RadialBlurHardness = new FKuroCurveFloat(NativePtr + __PropertyOffset_RadialBlurHardness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_RadialBlurHardness, value.NativePtr);
		}
	}

	public unsafe UTexture? RadialBlurMask
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_RadialBlurMask));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RadialBlurMask), value);
		}
	}

	public unsafe FVector2D RadialBlurMaskScale
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_RadialBlurMaskScale);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_RadialBlurMaskScale) = value;
		}
	}

	public FKuroCurveLinearColor RadialBlurMaskScaleOffset
	{
		get
		{
			FastCheckIsValid();
			return _RadialBlurMaskScaleOffset ?? (_RadialBlurMaskScaleOffset = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_RadialBlurMaskScaleOffset, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_RadialBlurMaskScaleOffset, value.NativePtr);
		}
	}

	public unsafe bool MainLightIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_MainLightIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_MainLightIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat MainLightIntensity
	{
		get
		{
			FastCheckIsValid();
			return _MainLightIntensity ?? (_MainLightIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainLightIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainLightIntensity, value.NativePtr);
		}
	}

	public unsafe bool MainLightColorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_MainLightColorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_MainLightColorOverride) = value;
		}
	}

	public FKuroCurveLinearColor MainLightColor
	{
		get
		{
			FastCheckIsValid();
			return _MainLightColor ?? (_MainLightColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_MainLightColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_MainLightColor, value.NativePtr);
		}
	}

	public unsafe bool SkyLightIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SkyLightIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SkyLightIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat SkyLightIntensity
	{
		get
		{
			FastCheckIsValid();
			return _SkyLightIntensity ?? (_SkyLightIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_SkyLightIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_SkyLightIntensity, value.NativePtr);
		}
	}

	public unsafe bool SkyLightColorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SkyLightColorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SkyLightColorOverride) = value;
		}
	}

	public FKuroCurveLinearColor SkyLightColor
	{
		get
		{
			FastCheckIsValid();
			return _SkyLightColor ?? (_SkyLightColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_SkyLightColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_SkyLightColor, value.NativePtr);
		}
	}

	public unsafe bool EnableEffectFog
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableEffectFog);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableEffectFog) = value;
		}
	}

	public FKuroCurveFloat EffectFogSwitch
	{
		get
		{
			FastCheckIsValid();
			return _EffectFogSwitch ?? (_EffectFogSwitch = new FKuroCurveFloat(NativePtr + __PropertyOffset_EffectFogSwitch, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_EffectFogSwitch, value.NativePtr);
		}
	}

	public FKuroCurveFloat KuroEffectFogBlendSceneFogMin
	{
		get
		{
			FastCheckIsValid();
			return _KuroEffectFogBlendSceneFogMin ?? (_KuroEffectFogBlendSceneFogMin = new FKuroCurveFloat(NativePtr + __PropertyOffset_KuroEffectFogBlendSceneFogMin, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_KuroEffectFogBlendSceneFogMin, value.NativePtr);
		}
	}

	public unsafe bool FogDensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FogDensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FogDensityOverride) = value;
		}
	}

	public FKuroCurveFloat FogDensity
	{
		get
		{
			FastCheckIsValid();
			return _FogDensity ?? (_FogDensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogDensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogDensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat FogStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _FogStartDistance ?? (_FogStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogStartDistance, value.NativePtr);
		}
	}

	public unsafe float FogFalloff
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FogFalloff);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FogFalloff) = value;
		}
	}

	public FKuroCurveFloat FogMaxOpacity
	{
		get
		{
			FastCheckIsValid();
			return _FogMaxOpacity ?? (_FogMaxOpacity = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogMaxOpacity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogMaxOpacity, value.NativePtr);
		}
	}

	public unsafe bool FogColorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FogColorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FogColorOverride) = value;
		}
	}

	public FKuroCurveLinearColor FogNearColor
	{
		get
		{
			FastCheckIsValid();
			return _FogNearColor ?? (_FogNearColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_FogNearColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_FogNearColor, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor FogFarColor
	{
		get
		{
			FastCheckIsValid();
			return _FogFarColor ?? (_FogFarColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_FogFarColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_FogFarColor, value.NativePtr);
		}
	}

	public FKuroCurveFloat FogNearColorDistance
	{
		get
		{
			FastCheckIsValid();
			return _FogNearColorDistance ?? (_FogNearColorDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogNearColorDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogNearColorDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat FogFarColorDistance
	{
		get
		{
			FastCheckIsValid();
			return _FogFarColorDistance ?? (_FogFarColorDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogFarColorDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogFarColorDistance, value.NativePtr);
		}
	}

	public unsafe float FogColorRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FogColorRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FogColorRatio) = value;
		}
	}

	public unsafe bool FogDistanceViewOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FogDistanceViewOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FogDistanceViewOverride) = value;
		}
	}

	public unsafe float FogFalloffFarSky
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FogFalloffFarSky);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FogFalloffFarSky) = value;
		}
	}

	public unsafe float FogMixDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FogMixDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FogMixDistance) = value;
		}
	}

	public unsafe float FogMixWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FogMixWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FogMixWidth) = value;
		}
	}

	public unsafe bool KuroBloomIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_KuroBloomIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_KuroBloomIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat KuroBloomIntensity
	{
		get
		{
			FastCheckIsValid();
			return _KuroBloomIntensity ?? (_KuroBloomIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_KuroBloomIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_KuroBloomIntensity, value.NativePtr);
		}
	}

	public unsafe bool KuroThresholdOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_KuroThresholdOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_KuroThresholdOverride) = value;
		}
	}

	public FKuroCurveFloat KuroThreshold
	{
		get
		{
			FastCheckIsValid();
			return _KuroThreshold ?? (_KuroThreshold = new FKuroCurveFloat(NativePtr + __PropertyOffset_KuroThreshold, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_KuroThreshold, value.NativePtr);
		}
	}

	public unsafe bool SceneFringeIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SceneFringeIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SceneFringeIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat SceneFringeIntensity
	{
		get
		{
			FastCheckIsValid();
			return _SceneFringeIntensity ?? (_SceneFringeIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_SceneFringeIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_SceneFringeIntensity, value.NativePtr);
		}
	}

	public unsafe bool StartOffsetOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_StartOffsetOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_StartOffsetOverride) = value;
		}
	}

	public FKuroCurveFloat StartOffset
	{
		get
		{
			FastCheckIsValid();
			return _StartOffset ?? (_StartOffset = new FKuroCurveFloat(NativePtr + __PropertyOffset_StartOffset, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StartOffset, value.NativePtr);
		}
	}

	public unsafe bool VignetteIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_VignetteIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_VignetteIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat VignetteIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VignetteIntensity ?? (_VignetteIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteHardness
	{
		get
		{
			FastCheckIsValid();
			return _VignetteHardness ?? (_VignetteHardness = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteHardness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteHardness, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteXScale
	{
		get
		{
			FastCheckIsValid();
			return _VignetteXScale ?? (_VignetteXScale = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteXScale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteXScale, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteYScale
	{
		get
		{
			FastCheckIsValid();
			return _VignetteYScale ?? (_VignetteYScale = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteYScale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteYScale, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteXPos
	{
		get
		{
			FastCheckIsValid();
			return _VignetteXPos ?? (_VignetteXPos = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteXPos, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteXPos, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteYPos
	{
		get
		{
			FastCheckIsValid();
			return _VignetteYPos ?? (_VignetteYPos = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteYPos, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteYPos, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor VignetteColor
	{
		get
		{
			FastCheckIsValid();
			return _VignetteColor ?? (_VignetteColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_VignetteColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_VignetteColor, value.NativePtr);
		}
	}

	public FKuroCurveFloat VignetteGain
	{
		get
		{
			FastCheckIsValid();
			return _VignetteGain ?? (_VignetteGain = new FKuroCurveFloat(NativePtr + __PropertyOffset_VignetteGain, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VignetteGain, value.NativePtr);
		}
	}

	public unsafe bool GrainJitterOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GrainJitterOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GrainJitterOverride) = value;
		}
	}

	public FKuroCurveFloat GrainJitter
	{
		get
		{
			FastCheckIsValid();
			return _GrainJitter ?? (_GrainJitter = new FKuroCurveFloat(NativePtr + __PropertyOffset_GrainJitter, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GrainJitter, value.NativePtr);
		}
	}

	public unsafe bool GrainIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GrainIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GrainIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat GrainIntensity
	{
		get
		{
			FastCheckIsValid();
			return _GrainIntensity ?? (_GrainIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_GrainIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GrainIntensity, value.NativePtr);
		}
	}

	public unsafe bool LutIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_LutIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_LutIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat LutIntensity
	{
		get
		{
			FastCheckIsValid();
			return _LutIntensity ?? (_LutIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_LutIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_LutIntensity, value.NativePtr);
		}
	}

	public unsafe bool LutTextureOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_LutTextureOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_LutTextureOverride) = value;
		}
	}

	public unsafe UTexture2D? LutTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_LutTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LutTexture), value);
		}
	}

	public unsafe bool SceneColorTintOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SceneColorTintOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SceneColorTintOverride) = value;
		}
	}

	public FKuroCurveLinearColor SceneColorTint
	{
		get
		{
			FastCheckIsValid();
			return _SceneColorTint ?? (_SceneColorTint = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_SceneColorTint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_SceneColorTint, value.NativePtr);
		}
	}

	public unsafe bool SceneColorDesaturateOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SceneColorDesaturateOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SceneColorDesaturateOverride) = value;
		}
	}

	public FKuroCurveFloat SceneColorDesaturate
	{
		get
		{
			FastCheckIsValid();
			return _SceneColorDesaturate ?? (_SceneColorDesaturate = new FKuroCurveFloat(NativePtr + __PropertyOffset_SceneColorDesaturate, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_SceneColorDesaturate, value.NativePtr);
		}
	}

	public unsafe bool TranslucentColorTintOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_TranslucentColorTintOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_TranslucentColorTintOverride) = value;
		}
	}

	public FKuroCurveLinearColor TranslucentColorTint
	{
		get
		{
			FastCheckIsValid();
			return _TranslucentColorTint ?? (_TranslucentColorTint = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_TranslucentColorTint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_TranslucentColorTint, value.NativePtr);
		}
	}

	public unsafe bool TranslucentColorDesaturateOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_TranslucentColorDesaturateOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_TranslucentColorDesaturateOverride) = value;
		}
	}

	public FKuroCurveFloat TranslucentColorDesaturate
	{
		get
		{
			FastCheckIsValid();
			return _TranslucentColorDesaturate ?? (_TranslucentColorDesaturate = new FKuroCurveFloat(NativePtr + __PropertyOffset_TranslucentColorDesaturate, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_TranslucentColorDesaturate, value.NativePtr);
		}
	}

	public unsafe bool FightTranslucentNoDesaturateOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FightTranslucentNoDesaturateOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FightTranslucentNoDesaturateOverride) = value;
		}
	}

	public unsafe bool FightTranslucentNoDesaturate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FightTranslucentNoDesaturate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FightTranslucentNoDesaturate) = value;
		}
	}

	public unsafe bool BlackWhiteFlashIntensityOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashIntensityOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashIntensityOverride) = value;
		}
	}

	public FKuroCurveFloat BlackWhiteFlashIntensity
	{
		get
		{
			FastCheckIsValid();
			return _BlackWhiteFlashIntensity ?? (_BlackWhiteFlashIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_BlackWhiteFlashIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BlackWhiteFlashIntensity, value.NativePtr);
		}
	}

	public unsafe bool BlackWhiteFlashFactorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashFactorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashFactorOverride) = value;
		}
	}

	public FKuroCurveFloat BlackWhiteFlashFactor
	{
		get
		{
			FastCheckIsValid();
			return _BlackWhiteFlashFactor ?? (_BlackWhiteFlashFactor = new FKuroCurveFloat(NativePtr + __PropertyOffset_BlackWhiteFlashFactor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BlackWhiteFlashFactor, value.NativePtr);
		}
	}

	public unsafe bool BlackWhiteFlashThresholdOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashThresholdOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashThresholdOverride) = value;
		}
	}

	public FKuroCurveFloat BlackWhiteFlashThreshold
	{
		get
		{
			FastCheckIsValid();
			return _BlackWhiteFlashThreshold ?? (_BlackWhiteFlashThreshold = new FKuroCurveFloat(NativePtr + __PropertyOffset_BlackWhiteFlashThreshold, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BlackWhiteFlashThreshold, value.NativePtr);
		}
	}

	public unsafe bool BlackWhiteFlashBlackAreaColorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashBlackAreaColorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashBlackAreaColorOverride) = value;
		}
	}

	public FKuroCurveLinearColor BlackWhiteFlashBlackAreaColor
	{
		get
		{
			FastCheckIsValid();
			return _BlackWhiteFlashBlackAreaColor ?? (_BlackWhiteFlashBlackAreaColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_BlackWhiteFlashBlackAreaColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_BlackWhiteFlashBlackAreaColor, value.NativePtr);
		}
	}

	public unsafe bool BlackWhiteFlashWhiteAreaColorOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashWhiteAreaColorOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlackWhiteFlashWhiteAreaColorOverride) = value;
		}
	}

	public FKuroCurveLinearColor BlackWhiteFlashWhiteAreaColor
	{
		get
		{
			FastCheckIsValid();
			return _BlackWhiteFlashWhiteAreaColor ?? (_BlackWhiteFlashWhiteAreaColor = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_BlackWhiteFlashWhiteAreaColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_BlackWhiteFlashWhiteAreaColor, value.NativePtr);
		}
	}

	public unsafe bool GrayGradationOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GrayGradationOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GrayGradationOverride) = value;
		}
	}

	public unsafe bool GrayGradationCullTranslucency
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GrayGradationCullTranslucency);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GrayGradationCullTranslucency) = value;
		}
	}

	public unsafe bool GrayGradationUsePlayerLocation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GrayGradationUsePlayerLocation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GrayGradationUsePlayerLocation) = value;
		}
	}

	public FKuroCurveFloat GrayGradationDegree
	{
		get
		{
			FastCheckIsValid();
			return _GrayGradationDegree ?? (_GrayGradationDegree = new FKuroCurveFloat(NativePtr + __PropertyOffset_GrayGradationDegree, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GrayGradationDegree, value.NativePtr);
		}
	}

	public FKuroCurveFloat GrayGradationLerpWidth
	{
		get
		{
			FastCheckIsValid();
			return _GrayGradationLerpWidth ?? (_GrayGradationLerpWidth = new FKuroCurveFloat(NativePtr + __PropertyOffset_GrayGradationLerpWidth, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GrayGradationLerpWidth, value.NativePtr);
		}
	}

	public unsafe UTexture2D? GrayGradationRampTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_GrayGradationRampTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GrayGradationRampTexture), value);
		}
	}

	public FKuroCurveLinearColor GrayGradationColorTint
	{
		get
		{
			FastCheckIsValid();
			return _GrayGradationColorTint ?? (_GrayGradationColorTint = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_GrayGradationColorTint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_GrayGradationColorTint, value.NativePtr);
		}
	}

	public FKuroCurveFloat GrayGradationBlendWeight
	{
		get
		{
			FastCheckIsValid();
			return _GrayGradationBlendWeight ?? (_GrayGradationBlendWeight = new FKuroCurveFloat(NativePtr + __PropertyOffset_GrayGradationBlendWeight, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_GrayGradationBlendWeight, value.NativePtr);
		}
	}

	public unsafe bool RetroFuturisticOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RetroFuturisticOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RetroFuturisticOverride) = value;
		}
	}

	public FKuroCurveFloat MainCenterMask
	{
		get
		{
			FastCheckIsValid();
			return _MainCenterMask ?? (_MainCenterMask = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainCenterMask, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainCenterMask, value.NativePtr);
		}
	}

	public FKuroCurveFloat MainCenterMaskRadius
	{
		get
		{
			FastCheckIsValid();
			return _MainCenterMaskRadius ?? (_MainCenterMaskRadius = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainCenterMaskRadius, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainCenterMaskRadius, value.NativePtr);
		}
	}

	public FKuroCurveFloat MainCenterMaskHardness
	{
		get
		{
			FastCheckIsValid();
			return _MainCenterMaskHardness ?? (_MainCenterMaskHardness = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainCenterMaskHardness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainCenterMaskHardness, value.NativePtr);
		}
	}

	public FKuroCurveFloat MainStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _MainStartDistance ?? (_MainStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainStartDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat MainCharacterIntensity
	{
		get
		{
			FastCheckIsValid();
			return _MainCharacterIntensity ?? (_MainCharacterIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_MainCharacterIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_MainCharacterIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VintageColorIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorIntensity ?? (_VintageColorIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VintageColorBlackPoint
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorBlackPoint ?? (_VintageColorBlackPoint = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorBlackPoint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorBlackPoint, value.NativePtr);
		}
	}

	public FKuroCurveFloat VintageColorWhitePoint
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorWhitePoint ?? (_VintageColorWhitePoint = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorWhitePoint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorWhitePoint, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSLinesColorIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSLinesColorIntensity ?? (_VHSLinesColorIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSLinesColorIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSLinesColorIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSLinesDistortIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSLinesDistortIntensity ?? (_VHSLinesDistortIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSLinesDistortIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSLinesDistortIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSEffectIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSEffectIntensity ?? (_VHSEffectIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSEffectIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSEffectIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesIntensity ?? (_VHSSpecklesIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesAmount
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesAmount ?? (_VHSSpecklesAmount = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesAmount, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesAmount, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesSize
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesSize ?? (_VHSSpecklesSize = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesSize, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesSize, value.NativePtr);
		}
	}

	public FKuroCurveFloat CRTDistortion
	{
		get
		{
			FastCheckIsValid();
			return _CRTDistortion ?? (_CRTDistortion = new FKuroCurveFloat(NativePtr + __PropertyOffset_CRTDistortion, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_CRTDistortion, value.NativePtr);
		}
	}

	public unsafe bool RetroFuturisticAdvancedOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RetroFuturisticAdvancedOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RetroFuturisticAdvancedOverride) = value;
		}
	}

	public FKuroCurveFloat VintageColorCenterMask
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorCenterMask ?? (_VintageColorCenterMask = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorCenterMask, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorCenterMask, value.NativePtr);
		}
	}

	public FKuroCurveFloat VintageColorStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorStartDistance ?? (_VintageColorStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorStartDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat VintageColorCharacterIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VintageColorCharacterIntensity ?? (_VintageColorCharacterIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VintageColorCharacterIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VintageColorCharacterIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSLinesCenterMask
	{
		get
		{
			FastCheckIsValid();
			return _VHSLinesCenterMask ?? (_VHSLinesCenterMask = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSLinesCenterMask, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSLinesCenterMask, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSLinesStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _VHSLinesStartDistance ?? (_VHSLinesStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSLinesStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSLinesStartDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSLinesCharacterIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSLinesCharacterIntensity ?? (_VHSLinesCharacterIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSLinesCharacterIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSLinesCharacterIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSEffectCenterMask
	{
		get
		{
			FastCheckIsValid();
			return _VHSEffectCenterMask ?? (_VHSEffectCenterMask = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSEffectCenterMask, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSEffectCenterMask, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSEffectStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _VHSEffectStartDistance ?? (_VHSEffectStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSEffectStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSEffectStartDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSEffectCharacterIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSEffectCharacterIntensity ?? (_VHSEffectCharacterIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSEffectCharacterIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSEffectCharacterIntensity, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesCenterMask
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesCenterMask ?? (_VHSSpecklesCenterMask = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesCenterMask, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesCenterMask, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesStartDistance
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesStartDistance ?? (_VHSSpecklesStartDistance = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesStartDistance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesStartDistance, value.NativePtr);
		}
	}

	public FKuroCurveFloat VHSSpecklesCharacterIntensity
	{
		get
		{
			FastCheckIsValid();
			return _VHSSpecklesCharacterIntensity ?? (_VHSSpecklesCharacterIntensity = new FKuroCurveFloat(NativePtr + __PropertyOffset_VHSSpecklesCharacterIntensity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_VHSSpecklesCharacterIntensity, value.NativePtr);
		}
	}

	public unsafe bool ScreenWaveOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ScreenWaveOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ScreenWaveOverride) = value;
		}
	}

	public unsafe bool UsePolarWavePattern
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UsePolarWavePattern);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UsePolarWavePattern) = value;
		}
	}

	public unsafe UTexture2D? WavePatternTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_WavePatternTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WavePatternTexture), value);
		}
	}

	public FKuroCurveLinearColor WavePatternScaleBias
	{
		get
		{
			FastCheckIsValid();
			return _WavePatternScaleBias ?? (_WavePatternScaleBias = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_WavePatternScaleBias, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_WavePatternScaleBias, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveRadius
	{
		get
		{
			FastCheckIsValid();
			return _WaveRadius ?? (_WaveRadius = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveRadius, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveRadius, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveRadiusSmooth
	{
		get
		{
			FastCheckIsValid();
			return _WaveRadiusSmooth ?? (_WaveRadiusSmooth = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveRadiusSmooth, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveRadiusSmooth, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveHeight
	{
		get
		{
			FastCheckIsValid();
			return _WaveHeight ?? (_WaveHeight = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveHeight, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveHeight, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveHeightSmooth
	{
		get
		{
			FastCheckIsValid();
			return _WaveHeightSmooth ?? (_WaveHeightSmooth = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveHeightSmooth, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveHeightSmooth, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveNormalSize
	{
		get
		{
			FastCheckIsValid();
			return _WaveNormalSize ?? (_WaveNormalSize = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveNormalSize, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveNormalSize, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveRoughness
	{
		get
		{
			FastCheckIsValid();
			return _WaveRoughness ?? (_WaveRoughness = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveRoughness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveRoughness, value.NativePtr);
		}
	}

	public unsafe UTexture2D? WaveDissolveTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_WaveDissolveTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WaveDissolveTexture), value);
		}
	}

	public FKuroCurveLinearColor WaveDissolveScaleBias
	{
		get
		{
			FastCheckIsValid();
			return _WaveDissolveScaleBias ?? (_WaveDissolveScaleBias = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_WaveDissolveScaleBias, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_WaveDissolveScaleBias, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveDissolveProgress
	{
		get
		{
			FastCheckIsValid();
			return _WaveDissolveProgress ?? (_WaveDissolveProgress = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveDissolveProgress, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveDissolveProgress, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveDissolveSmooth
	{
		get
		{
			FastCheckIsValid();
			return _WaveDissolveSmooth ?? (_WaveDissolveSmooth = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveDissolveSmooth, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveDissolveSmooth, value.NativePtr);
		}
	}

	public unsafe UTexture2D? WaveColorTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_WaveColorTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WaveColorTexture), value);
		}
	}

	public FKuroCurveLinearColor WaveColorScaleBias
	{
		get
		{
			FastCheckIsValid();
			return _WaveColorScaleBias ?? (_WaveColorScaleBias = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_WaveColorScaleBias, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_WaveColorScaleBias, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor WaveColorTextureTint
	{
		get
		{
			FastCheckIsValid();
			return _WaveColorTextureTint ?? (_WaveColorTextureTint = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_WaveColorTextureTint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_WaveColorTextureTint, value.NativePtr);
		}
	}

	public FKuroCurveFloat WaveAmplitude
	{
		get
		{
			FastCheckIsValid();
			return _WaveAmplitude ?? (_WaveAmplitude = new FKuroCurveFloat(NativePtr + __PropertyOffset_WaveAmplitude, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_WaveAmplitude, value.NativePtr);
		}
	}

	public unsafe bool AutoExposureOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AutoExposureOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AutoExposureOverride) = value;
		}
	}

	public FKuroCurveFloat AutoExposureMinBrightness
	{
		get
		{
			FastCheckIsValid();
			return _AutoExposureMinBrightness ?? (_AutoExposureMinBrightness = new FKuroCurveFloat(NativePtr + __PropertyOffset_AutoExposureMinBrightness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_AutoExposureMinBrightness, value.NativePtr);
		}
	}

	public FKuroCurveFloat AutoExposureMaxBrightness
	{
		get
		{
			FastCheckIsValid();
			return _AutoExposureMaxBrightness ?? (_AutoExposureMaxBrightness = new FKuroCurveFloat(NativePtr + __PropertyOffset_AutoExposureMaxBrightness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_AutoExposureMaxBrightness, value.NativePtr);
		}
	}

	public unsafe UKuroWeatherDataAsset? WeatherDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroWeatherDataAsset>((void**)(NativePtr + __PropertyOffset_WeatherDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WeatherDataAsset), value);
		}
	}

	public unsafe bool BurstDissolveOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BurstDissolveOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BurstDissolveOverride) = value;
		}
	}

	public unsafe UTexture2D? BurstDissolveTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_BurstDissolveTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BurstDissolveTexture), value);
		}
	}

	public FKuroCurveFloat BurstDissolveThreshold
	{
		get
		{
			FastCheckIsValid();
			return _BurstDissolveThreshold ?? (_BurstDissolveThreshold = new FKuroCurveFloat(NativePtr + __PropertyOffset_BurstDissolveThreshold, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BurstDissolveThreshold, value.NativePtr);
		}
	}

	public FKuroCurveFloat BurstDissolveSmooth
	{
		get
		{
			FastCheckIsValid();
			return _BurstDissolveSmooth ?? (_BurstDissolveSmooth = new FKuroCurveFloat(NativePtr + __PropertyOffset_BurstDissolveSmooth, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BurstDissolveSmooth, value.NativePtr);
		}
	}

	public FKuroCurveFloat BurstClipThreshold
	{
		get
		{
			FastCheckIsValid();
			return _BurstClipThreshold ?? (_BurstClipThreshold = new FKuroCurveFloat(NativePtr + __PropertyOffset_BurstClipThreshold, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_BurstClipThreshold, value.NativePtr);
		}
	}

	public unsafe bool SkyBoxOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SkyBoxOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SkyBoxOverride) = value;
		}
	}

	public unsafe bool ColorGradingOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ColorGradingOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ColorGradingOverride) = value;
		}
	}

	public FKuroCurveFloat Desaturate
	{
		get
		{
			FastCheckIsValid();
			return _Desaturate ?? (_Desaturate = new FKuroCurveFloat(NativePtr + __PropertyOffset_Desaturate, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_Desaturate, value.NativePtr);
		}
	}

	public FKuroCurveLinearColor Tint
	{
		get
		{
			FastCheckIsValid();
			return _Tint ?? (_Tint = new FKuroCurveLinearColor(NativePtr + __PropertyOffset_Tint, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), NativePtr + __PropertyOffset_Tint, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelPostProcess()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelPostProcess(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelPostProcess()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelPostProcess");
	}

	protected UEffectModelPostProcess(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
