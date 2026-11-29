using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.LightComponent")]
[UnrealStructLayout(1088, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1088)]
public abstract class ULightComponent : ULightComponentBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.LightComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Temperature;

	internal static int __PropertyOffset_MinDrawDistance;

	internal static int __PropertyOffset_MaxDrawDistance;

	internal static int __PropertyOffset_MinDistanceFadeRange;

	internal static int __PropertyOffset_MaxDistanceFadeRange;

	internal static int __PropertyOffset_IgnoreLightVolumeDistanceCull;

	internal static int __PropertyOffset_bSyncToToonLight;

	internal static int __PropertyOffset_CustomCullFlag;

	internal static int __PropertyOffset_LightQualityType;

	internal static int __PropertyOffset_LightQualityType_PC;

	internal static int __PropertyOffset_LightShadowQualityType_PC;

	internal static int __PropertyOffset_bUseTemperature;

	internal static byte __PropertyMask_bUseTemperature;

	internal static int __PropertyOffset_ShadowMapChannel_DEPRECATED;

	internal static int __PropertyOffset_MinRoughness_DEPRECATED;

	internal static int __PropertyOffset_SpecularScale;

	internal static int __PropertyOffset_ShadowResolutionScale;

	internal static int __PropertyOffset_ShadowBias;

	internal static int __PropertyOffset_ShadowSlopeBias;

	internal static int __PropertyOffset_ShadowSharpen;

	internal static int __PropertyOffset_ContactShadowLength;

	internal static int __PropertyOffset_ContactShadowNearLength;

	internal static int __PropertyOffset_ContactShadowLengthInWS;

	internal static byte __PropertyMask_ContactShadowLengthInWS;

	internal static int __PropertyOffset_ContactShadowCastingIntensity;

	internal static int __PropertyOffset_ContactShadowFoliageCastingIntensity;

	internal static int __PropertyOffset_ContactShadowFadeDistance;

	internal static int __PropertyOffset_ContactShadowBeginFadeDistance;

	internal static int __PropertyOffset_InverseSquaredFalloff_DEPRECATED;

	internal static byte __PropertyMask_InverseSquaredFalloff_DEPRECATED;

	internal static int __PropertyOffset_CastTranslucentShadows;

	internal static byte __PropertyMask_CastTranslucentShadows;

	internal static int __PropertyOffset_bCastShadowsFromCinematicObjectsOnly;

	internal static byte __PropertyMask_bCastShadowsFromCinematicObjectsOnly;

	internal static int __PropertyOffset_bAffectDynamicIndirectLighting;

	internal static byte __PropertyMask_bAffectDynamicIndirectLighting;

	internal static int __PropertyOffset_bForceCachedShadowsForMovablePrimitives;

	internal static byte __PropertyMask_bForceCachedShadowsForMovablePrimitives;

	internal static int __PropertyOffset_bAllowMegaLights;

	internal static byte __PropertyMask_bAllowMegaLights;

	internal static int __PropertyOffset_LightFunctionMaterial;

	internal static int __PropertyOffset_VolumetricLightFunctionMaterial;

	internal static int __PropertyOffset_LightFunctionScale;

	internal static int __PropertyOffset_IESTexture;

	internal static int __PropertyOffset_bUseIESBrightness;

	internal static byte __PropertyMask_bUseIESBrightness;

	internal static int __PropertyOffset_IESBrightnessScale;

	internal static int __PropertyOffset_LightFunctionFadeDistance;

	internal static int __PropertyOffset_DisabledBrightness;

	internal static int __PropertyOffset_bEnableLightShaftBloom;

	internal static byte __PropertyMask_bEnableLightShaftBloom;

	internal static int __PropertyOffset_BloomScale;

	internal static int __PropertyOffset_BloomThreshold;

	internal static int __PropertyOffset_BloomMaxBrightness;

	internal static int __PropertyOffset_BloomTint;

	internal static int __PropertyOffset_bUseRayTracedDistanceFieldShadows;

	internal static int __PropertyOffset_RayStartOffsetDepthScale;

	internal static int __PropertyOffset_bEnableLightShaftOcclusion;

	internal static byte __PropertyMask_bEnableLightShaftOcclusion;

	internal static int __PropertyOffset_OcclusionMaskDarkness;

	internal static int __PropertyOffset_OcclusionDepthRange;

	internal static int __PropertyOffset_CastDynamicShadowInCaveFadeIntensity;

	internal static int __PropertyOffset_ToonPointLightFallOff;

	internal static int __PropertyOffset_bUsePointLightFallOffColor;

	internal static int __PropertyOffset_ToonDistanceBlendAtten;

	internal static int __PropertyOffset_ToonDistanceBlendIntensity;

	internal static int __PropertyOffset_ToonLightingPriority;

	internal static int __PropertyOffset_ToonIntensity;

	internal static int __PropertyOffset_ToonColor;

	internal static int __PropertyOffset_ToonShadowColorIntensity;

	internal static int __PropertyOffset_ToonBaseColorIntensity;

	internal static int __PropertyOffset_ToonRealTimeShadowIntensity;

	internal static int __PropertyOffset_ToonHardShadowIntensity;

	internal static int __PropertyOffset_ToonHardShadowRange;

	internal static int __PropertyOffset_ToonHardBaseColor;

	internal static int __PropertyOffset_ToonHardShadowColor;

	internal static int __PropertyOffset_ToonHardShadowBlend;

	internal static int __PropertyOffset_IsUIScenePrimitive;

	public unsafe float Temperature
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Temperature);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Temperature) = value;
		}
	}

	public unsafe float MinDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDrawDistance) = value;
		}
	}

	public unsafe float MaxDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDrawDistance) = value;
		}
	}

	public unsafe float MinDistanceFadeRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDistanceFadeRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDistanceFadeRange) = value;
		}
	}

	public unsafe float MaxDistanceFadeRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDistanceFadeRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDistanceFadeRange) = value;
		}
	}

	public unsafe bool IgnoreLightVolumeDistanceCull
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreLightVolumeDistanceCull);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreLightVolumeDistanceCull) = value;
		}
	}

	public unsafe bool bSyncToToonLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSyncToToonLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSyncToToonLight) = value;
		}
	}

	public unsafe int CustomCullFlag
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CustomCullFlag);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CustomCullFlag) = value;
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

	public unsafe TEnumAsByte<ELightQualityType> LightQualityType_PC
	{
		get
		{
			return *(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightQualityType_PC);
		}
		set
		{
			*(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightQualityType_PC) = value;
		}
	}

	public unsafe TEnumAsByte<ELightQualityType> LightShadowQualityType_PC
	{
		get
		{
			return *(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightShadowQualityType_PC);
		}
		set
		{
			*(TEnumAsByte<ELightQualityType>*)(NativePtr + __PropertyOffset_LightShadowQualityType_PC) = value;
		}
	}

	public unsafe bool bUseTemperature
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseTemperature) & __PropertyMask_bUseTemperature) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseTemperature) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseTemperature) & ~__PropertyMask_bUseTemperature) | (value ? __PropertyMask_bUseTemperature : 0));
		}
	}

	public unsafe int ShadowMapChannel_DEPRECATED
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ShadowMapChannel_DEPRECATED);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ShadowMapChannel_DEPRECATED) = value;
		}
	}

	public unsafe float MinRoughness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinRoughness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinRoughness_DEPRECATED) = value;
		}
	}

	public unsafe float SpecularScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpecularScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpecularScale) = value;
		}
	}

	public unsafe float ShadowResolutionScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowResolutionScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowResolutionScale) = value;
		}
	}

	public unsafe float ShadowBias
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowBias);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowBias) = value;
		}
	}

	public unsafe float ShadowSlopeBias
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowSlopeBias);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowSlopeBias) = value;
		}
	}

	public unsafe float ShadowSharpen
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowSharpen);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowSharpen) = value;
		}
	}

	public unsafe float ContactShadowLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowLength) = value;
		}
	}

	public unsafe float ContactShadowNearLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowNearLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowNearLength) = value;
		}
	}

	public unsafe bool ContactShadowLengthInWS
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ContactShadowLengthInWS) & __PropertyMask_ContactShadowLengthInWS) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ContactShadowLengthInWS) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ContactShadowLengthInWS) & ~__PropertyMask_ContactShadowLengthInWS) | (value ? __PropertyMask_ContactShadowLengthInWS : 0));
		}
	}

	public unsafe float ContactShadowCastingIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowCastingIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowCastingIntensity) = value;
		}
	}

	public unsafe float ContactShadowFoliageCastingIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowFoliageCastingIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowFoliageCastingIntensity) = value;
		}
	}

	public unsafe float ContactShadowFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowFadeDistance) = value;
		}
	}

	public unsafe float ContactShadowBeginFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ContactShadowBeginFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ContactShadowBeginFadeDistance) = value;
		}
	}

	public unsafe bool InverseSquaredFalloff_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_InverseSquaredFalloff_DEPRECATED) & __PropertyMask_InverseSquaredFalloff_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_InverseSquaredFalloff_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_InverseSquaredFalloff_DEPRECATED) & ~__PropertyMask_InverseSquaredFalloff_DEPRECATED) | (value ? __PropertyMask_InverseSquaredFalloff_DEPRECATED : 0));
		}
	}

	public unsafe bool CastTranslucentShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastTranslucentShadows) & __PropertyMask_CastTranslucentShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastTranslucentShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastTranslucentShadows) & ~__PropertyMask_CastTranslucentShadows) | (value ? __PropertyMask_CastTranslucentShadows : 0));
		}
	}

	public unsafe bool bCastShadowsFromCinematicObjectsOnly
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowsFromCinematicObjectsOnly) & __PropertyMask_bCastShadowsFromCinematicObjectsOnly) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowsFromCinematicObjectsOnly) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowsFromCinematicObjectsOnly) & ~__PropertyMask_bCastShadowsFromCinematicObjectsOnly) | (value ? __PropertyMask_bCastShadowsFromCinematicObjectsOnly : 0));
		}
	}

	public unsafe bool bAffectDynamicIndirectLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & __PropertyMask_bAffectDynamicIndirectLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & ~__PropertyMask_bAffectDynamicIndirectLighting) | (value ? __PropertyMask_bAffectDynamicIndirectLighting : 0));
		}
	}

	public unsafe bool bForceCachedShadowsForMovablePrimitives
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceCachedShadowsForMovablePrimitives) & __PropertyMask_bForceCachedShadowsForMovablePrimitives) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceCachedShadowsForMovablePrimitives) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceCachedShadowsForMovablePrimitives) & ~__PropertyMask_bForceCachedShadowsForMovablePrimitives) | (value ? __PropertyMask_bForceCachedShadowsForMovablePrimitives : 0));
		}
	}

	public unsafe bool bAllowMegaLights
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowMegaLights) & __PropertyMask_bAllowMegaLights) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowMegaLights) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowMegaLights) & ~__PropertyMask_bAllowMegaLights) | (value ? __PropertyMask_bAllowMegaLights : 0));
		}
	}

	public unsafe UMaterialInterface? LightFunctionMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_LightFunctionMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LightFunctionMaterial), value);
		}
	}

	public unsafe UMaterialInterface? VolumetricLightFunctionMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_VolumetricLightFunctionMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_VolumetricLightFunctionMaterial), value);
		}
	}

	public unsafe FVector LightFunctionScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LightFunctionScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LightFunctionScale) = value;
		}
	}

	public unsafe UTextureLightProfile? IESTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureLightProfile>((void**)(NativePtr + __PropertyOffset_IESTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_IESTexture), value);
		}
	}

	public unsafe bool bUseIESBrightness
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseIESBrightness) & __PropertyMask_bUseIESBrightness) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseIESBrightness) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseIESBrightness) & ~__PropertyMask_bUseIESBrightness) | (value ? __PropertyMask_bUseIESBrightness : 0));
		}
	}

	public unsafe float IESBrightnessScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IESBrightnessScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IESBrightnessScale) = value;
		}
	}

	public unsafe float LightFunctionFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightFunctionFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightFunctionFadeDistance) = value;
		}
	}

	public unsafe float DisabledBrightness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DisabledBrightness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DisabledBrightness) = value;
		}
	}

	public unsafe bool bEnableLightShaftBloom
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableLightShaftBloom) & __PropertyMask_bEnableLightShaftBloom) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableLightShaftBloom) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableLightShaftBloom) & ~__PropertyMask_bEnableLightShaftBloom) | (value ? __PropertyMask_bEnableLightShaftBloom : 0));
		}
	}

	public unsafe float BloomScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BloomScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BloomScale) = value;
		}
	}

	public unsafe float BloomThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BloomThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BloomThreshold) = value;
		}
	}

	public unsafe float BloomMaxBrightness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BloomMaxBrightness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BloomMaxBrightness) = value;
		}
	}

	public unsafe FColor BloomTint
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_BloomTint);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_BloomTint) = value;
		}
	}

	public unsafe bool bUseRayTracedDistanceFieldShadows
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseRayTracedDistanceFieldShadows);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseRayTracedDistanceFieldShadows) = value;
		}
	}

	public unsafe float RayStartOffsetDepthScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RayStartOffsetDepthScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RayStartOffsetDepthScale) = value;
		}
	}

	public unsafe bool bEnableLightShaftOcclusion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableLightShaftOcclusion) & __PropertyMask_bEnableLightShaftOcclusion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableLightShaftOcclusion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableLightShaftOcclusion) & ~__PropertyMask_bEnableLightShaftOcclusion) | (value ? __PropertyMask_bEnableLightShaftOcclusion : 0));
		}
	}

	public unsafe float OcclusionMaskDarkness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OcclusionMaskDarkness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OcclusionMaskDarkness) = value;
		}
	}

	public unsafe float OcclusionDepthRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OcclusionDepthRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OcclusionDepthRange) = value;
		}
	}

	public unsafe float CastDynamicShadowInCaveFadeIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CastDynamicShadowInCaveFadeIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CastDynamicShadowInCaveFadeIntensity) = value;
		}
	}

	public unsafe float ToonPointLightFallOff
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonPointLightFallOff);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonPointLightFallOff) = value;
		}
	}

	public unsafe bool bUsePointLightFallOffColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUsePointLightFallOffColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUsePointLightFallOffColor) = value;
		}
	}

	public unsafe float ToonDistanceBlendAtten
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonDistanceBlendAtten);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonDistanceBlendAtten) = value;
		}
	}

	public unsafe float ToonDistanceBlendIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonDistanceBlendIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonDistanceBlendIntensity) = value;
		}
	}

	public unsafe int ToonLightingPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ToonLightingPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ToonLightingPriority) = value;
		}
	}

	public unsafe float ToonIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonIntensity) = value;
		}
	}

	public unsafe FColor ToonColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_ToonColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_ToonColor) = value;
		}
	}

	public unsafe float ToonShadowColorIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonShadowColorIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonShadowColorIntensity) = value;
		}
	}

	public unsafe float ToonBaseColorIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonBaseColorIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonBaseColorIntensity) = value;
		}
	}

	public unsafe float ToonRealTimeShadowIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonRealTimeShadowIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonRealTimeShadowIntensity) = value;
		}
	}

	public unsafe float ToonHardShadowIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonHardShadowIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonHardShadowIntensity) = value;
		}
	}

	public unsafe float ToonHardShadowRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonHardShadowRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonHardShadowRange) = value;
		}
	}

	public unsafe FLinearColor ToonHardBaseColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ToonHardBaseColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ToonHardBaseColor) = value;
		}
	}

	public unsafe FLinearColor ToonHardShadowColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ToonHardShadowColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ToonHardShadowColor) = value;
		}
	}

	public unsafe float ToonHardShadowBlend
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToonHardShadowBlend);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToonHardShadowBlend) = value;
		}
	}

	public unsafe bool IsUIScenePrimitive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUIScenePrimitive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUIScenePrimitive) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SyncToToonLight()
	{
		__SyncToToonLight_Internal(NativePtr);
	}

	public void SetVolumetricScatteringIntensity(float NewIntensity)
	{
		__SetVolumetricScatteringIntensity_Internal(NativePtr, NewIntensity);
	}

	public void SetVolumetricLightFunctionMaterial(UMaterialInterface? NewLightFunctionMaterial)
	{
		__SetVolumetricLightFunctionMaterial_Internal(NativePtr, NewLightFunctionMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetUsePointLightFallOffColor(bool InUsePointLightFallOffColor)
	{
		__SetUsePointLightFallOffColor_Internal(NativePtr, InUsePointLightFallOffColor);
	}

	public void SetUseIESBrightness(bool bNewValue)
	{
		__SetUseIESBrightness_Internal(NativePtr, bNewValue);
	}

	public void SetTransmission(bool bNewValue)
	{
		__SetTransmission_Internal(NativePtr, bNewValue);
	}

	public void SetToonShadowColorIntensity(float InToonShadowColorIntensity)
	{
		__SetToonShadowColorIntensity_Internal(NativePtr, InToonShadowColorIntensity);
	}

	public void SetToonRealTimeShadowIntensity(float InToonRealTimeShadowIntensity)
	{
		__SetToonRealTimeShadowIntensity_Internal(NativePtr, InToonRealTimeShadowIntensity);
	}

	public void SetToonPointLightFallOff(float InToonPointLightFallOff)
	{
		__SetToonPointLightFallOff_Internal(NativePtr, InToonPointLightFallOff);
	}

	public void SetToonLightingPriority(int InToonLightingPriority)
	{
		__SetToonLightingPriority_Internal(NativePtr, InToonLightingPriority);
	}

	public void SetToonIntensity(float InToonIntensity)
	{
		__SetToonIntensity_Internal(NativePtr, InToonIntensity);
	}

	public void SetToonHardShadowRange(float InToonHardShadowRange)
	{
		__SetToonHardShadowRange_Internal(NativePtr, InToonHardShadowRange);
	}

	public void SetToonHardShadowIntensity(float InToonHardShadowIntensity)
	{
		__SetToonHardShadowIntensity_Internal(NativePtr, InToonHardShadowIntensity);
	}

	public void SetToonHardShadowColor(FLinearColor InToonHardShadowColor)
	{
		__SetToonHardShadowColor_Internal(NativePtr, InToonHardShadowColor);
	}

	public void SetToonHardShadowBlend(float InToonHardShadowBlend)
	{
		__SetToonHardShadowBlend_Internal(NativePtr, InToonHardShadowBlend);
	}

	public void SetToonHardBaseColor(FLinearColor InToonHardBaseColor)
	{
		__SetToonHardBaseColor_Internal(NativePtr, InToonHardBaseColor);
	}

	public void SetToonDistanceBlendIntensity(float InToonDistanceBlendIntensity)
	{
		__SetToonDistanceBlendIntensity_Internal(NativePtr, InToonDistanceBlendIntensity);
	}

	public void SetToonDistanceBlendAtten(float InToonDistanceBlendAtten)
	{
		__SetToonDistanceBlendAtten_Internal(NativePtr, InToonDistanceBlendAtten);
	}

	public void SetToonBaseColorIntensity(float InToonBaseColorIntensity)
	{
		__SetToonBaseColorIntensity_Internal(NativePtr, InToonBaseColorIntensity);
	}

	public void SetTemperature(float NewTemperature)
	{
		__SetTemperature_Internal(NativePtr, NewTemperature);
	}

	public void SetSpecularScale(float NewValue)
	{
		__SetSpecularScale_Internal(NativePtr, NewValue);
	}

	public void SetShadowSlopeBias(float NewValue)
	{
		__SetShadowSlopeBias_Internal(NativePtr, NewValue);
	}

	public void SetShadowBias(float NewValue)
	{
		__SetShadowBias_Internal(NativePtr, NewValue);
	}

	public void SetOcclusionMaskDarkness(float NewValue)
	{
		__SetOcclusionMaskDarkness_Internal(NativePtr, NewValue);
	}

	public void SetOcclusionDepthRange(float NewValue)
	{
		__SetOcclusionDepthRange_Internal(NativePtr, NewValue);
	}

	public void SetMinDrawDistance(float InMinDrawDistance)
	{
		__SetMinDrawDistance_Internal(NativePtr, InMinDrawDistance);
	}

	public void SetMinDistanceFadeRange(float InMinDistanceFadeRange)
	{
		__SetMinDistanceFadeRange_Internal(NativePtr, InMinDistanceFadeRange);
	}

	public void SetMaxDrawDistance(float InMaxDrawDistance)
	{
		__SetMaxDrawDistance_Internal(NativePtr, InMaxDrawDistance);
	}

	public void SetMaxDistanceFadeRange(float InMaxDistanceFadeRange)
	{
		__SetMaxDistanceFadeRange_Internal(NativePtr, InMaxDistanceFadeRange);
	}

	public void SetLightToonIntensity(float NewIntensity)
	{
		__SetLightToonIntensity_Internal(NativePtr, NewIntensity);
	}

	public void SetLightToonColor(FLinearColor NewLightColor, bool bSRGB = true)
	{
		__SetLightToonColor_Internal(NativePtr, NewLightColor, bSRGB);
	}

	public void SetLightShadowQualityType_PC(ELightQualityType InLightQualityType)
	{
		__SetLightShadowQualityType_PC_Internal(NativePtr, InLightQualityType);
	}

	public void SetLightQualityType_PC(ELightQualityType InLightQualityType)
	{
		__SetLightQualityType_PC_Internal(NativePtr, InLightQualityType);
	}

	public void SetLightQualityType(ELightQualityType InLightQualityType)
	{
		__SetLightQualityType_Internal(NativePtr, InLightQualityType);
	}

	public void SetLightingChannels(bool bChannel0, bool bChannel1, bool bChannel2)
	{
		__SetLightingChannels_Internal(NativePtr, bChannel0, bChannel1, bChannel2);
	}

	public void SetLightFunctionScale(FVector NewLightFunctionScale)
	{
		__SetLightFunctionScale_Internal(NativePtr, NewLightFunctionScale);
	}

	public void SetLightFunctionMaterial(UMaterialInterface? NewLightFunctionMaterial)
	{
		__SetLightFunctionMaterial_Internal(NativePtr, NewLightFunctionMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetLightFunctionFadeDistance(float NewLightFunctionFadeDistance)
	{
		__SetLightFunctionFadeDistance_Internal(NativePtr, NewLightFunctionFadeDistance);
	}

	public void SetLightFunctionDisabledBrightness(float NewValue)
	{
		__SetLightFunctionDisabledBrightness_Internal(NativePtr, NewValue);
	}

	public void SetLightColor(FLinearColor NewLightColor, bool bSRGB = true)
	{
		__SetLightColor_Internal(NativePtr, NewLightColor, bSRGB);
	}

	public void SetIsUIScenePrimitive(bool bValue)
	{
		__SetIsUIScenePrimitive_Internal(NativePtr, bValue);
	}

	public void SetIntensity(float NewIntensity)
	{
		__SetIntensity_Internal(NativePtr, NewIntensity);
	}

	public void SetIndirectLightingIntensity(float NewIntensity)
	{
		__SetIndirectLightingIntensity_Internal(NativePtr, NewIntensity);
	}

	public void SetIgnoreLightVolumeDistanceCull(bool IsIgnoreVolumeDistanceCull)
	{
		__SetIgnoreLightVolumeDistanceCull_Internal(NativePtr, IsIgnoreVolumeDistanceCull);
	}

	public void SetIESTexture(UTextureLightProfile? NewValue)
	{
		__SetIESTexture_Internal(NativePtr, NewValue?.NativePtr ?? IntPtr.Zero);
	}

	public void SetIESBrightnessScale(float NewValue)
	{
		__SetIESBrightnessScale_Internal(NativePtr, NewValue);
	}

	public void SetForceCachedShadowsForMovablePrimitives(bool bNewValue)
	{
		__SetForceCachedShadowsForMovablePrimitives_Internal(NativePtr, bNewValue);
	}

	public void SetEnableLightShaftOcclusion(bool bNewValue)
	{
		__SetEnableLightShaftOcclusion_Internal(NativePtr, bNewValue);
	}

	public void SetEnableLightShaftBloom(bool bNewValue)
	{
		__SetEnableLightShaftBloom_Internal(NativePtr, bNewValue);
	}

	public void SetCastDynamicShadowInCaveFadeIntensity(float InCastDynamicShadowInCaveFadeIntensity)
	{
		__SetCastDynamicShadowInCaveFadeIntensity_Internal(NativePtr, InCastDynamicShadowInCaveFadeIntensity);
	}

	public void SetBloomTint(FColor NewValue)
	{
		__SetBloomTint_Internal(NativePtr, NewValue);
	}

	public void SetBloomThreshold(float NewValue)
	{
		__SetBloomThreshold_Internal(NativePtr, NewValue);
	}

	public void SetBloomScale(float NewValue)
	{
		__SetBloomScale_Internal(NativePtr, NewValue);
	}

	public void SetBloomMaxBrightness(float NewValue)
	{
		__SetBloomMaxBrightness_Internal(NativePtr, NewValue);
	}

	public void SetAffectTranslucentLighting(bool bNewValue)
	{
		__SetAffectTranslucentLighting_Internal(NativePtr, bNewValue);
	}

	public void SetAffectDynamicIndirectLighting(bool bNewValue)
	{
		__SetAffectDynamicIndirectLighting_Internal(NativePtr, bNewValue);
	}

	public bool GetUsePointLightFallOffColor()
	{
		return __GetUsePointLightFallOffColor_Internal(NativePtr);
	}

	public float GetToonPointLightFallOff()
	{
		return __GetToonPointLightFallOff_Internal(NativePtr);
	}

	public float GetToonIntensity()
	{
		return __GetToonIntensity_Internal(NativePtr);
	}

	public FLinearColor GetLightToonColor()
	{
		return __GetLightToonColor_Internal(NativePtr);
	}

	public TEnumAsByte<ELightQualityType> GetLightShadowQualityType_PC()
	{
		return __GetLightShadowQualityType_PC_Internal(NativePtr);
	}

	public TEnumAsByte<ELightQualityType> GetLightQualityType_PC()
	{
		return __GetLightQualityType_PC_Internal(NativePtr);
	}

	public TEnumAsByte<ELightQualityType> GetLightQualityType()
	{
		return __GetLightQualityType_Internal(NativePtr);
	}

	public bool GetIgnoreLightVolumeDistanceCull()
	{
		return __GetIgnoreLightVolumeDistanceCull_Internal(NativePtr);
	}

	public float GetCastDynamicShadowInCaveFadeIntensity()
	{
		return __GetCastDynamicShadowInCaveFadeIntensity_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SyncToToonLight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVolumetricScatteringIntensity_Internal(nint @this, float NewIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVolumetricLightFunctionMaterial_Internal(nint @this, nint NewLightFunctionMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUsePointLightFallOffColor_Internal(nint @this, bool InUsePointLightFallOffColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseIESBrightness_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransmission_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonShadowColorIntensity_Internal(nint @this, float InToonShadowColorIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonRealTimeShadowIntensity_Internal(nint @this, float InToonRealTimeShadowIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonPointLightFallOff_Internal(nint @this, float InToonPointLightFallOff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonLightingPriority_Internal(nint @this, int InToonLightingPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonIntensity_Internal(nint @this, float InToonIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonHardShadowRange_Internal(nint @this, float InToonHardShadowRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonHardShadowIntensity_Internal(nint @this, float InToonHardShadowIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonHardShadowColor_Internal(nint @this, FLinearColor InToonHardShadowColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonHardShadowBlend_Internal(nint @this, float InToonHardShadowBlend);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonHardBaseColor_Internal(nint @this, FLinearColor InToonHardBaseColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonDistanceBlendIntensity_Internal(nint @this, float InToonDistanceBlendIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonDistanceBlendAtten_Internal(nint @this, float InToonDistanceBlendAtten);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonBaseColorIntensity_Internal(nint @this, float InToonBaseColorIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTemperature_Internal(nint @this, float NewTemperature);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpecularScale_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowSlopeBias_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowBias_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOcclusionMaskDarkness_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOcclusionDepthRange_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinDrawDistance_Internal(nint @this, float InMinDrawDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinDistanceFadeRange_Internal(nint @this, float InMinDistanceFadeRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxDrawDistance_Internal(nint @this, float InMaxDrawDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxDistanceFadeRange_Internal(nint @this, float InMaxDistanceFadeRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightToonIntensity_Internal(nint @this, float NewIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightToonColor_Internal(nint @this, FLinearColor NewLightColor, bool bSRGB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightShadowQualityType_PC_Internal(nint @this, TEnumAsByte<ELightQualityType> InLightQualityType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightQualityType_PC_Internal(nint @this, TEnumAsByte<ELightQualityType> InLightQualityType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightQualityType_Internal(nint @this, TEnumAsByte<ELightQualityType> InLightQualityType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightingChannels_Internal(nint @this, bool bChannel0, bool bChannel1, bool bChannel2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionScale_Internal(nint @this, FVector NewLightFunctionScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionMaterial_Internal(nint @this, nint NewLightFunctionMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionFadeDistance_Internal(nint @this, float NewLightFunctionFadeDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionDisabledBrightness_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightColor_Internal(nint @this, FLinearColor NewLightColor, bool bSRGB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUIScenePrimitive_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIntensity_Internal(nint @this, float NewIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIndirectLightingIntensity_Internal(nint @this, float NewIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreLightVolumeDistanceCull_Internal(nint @this, bool IsIgnoreVolumeDistanceCull);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIESTexture_Internal(nint @this, nint NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIESBrightnessScale_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceCachedShadowsForMovablePrimitives_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableLightShaftOcclusion_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableLightShaftBloom_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastDynamicShadowInCaveFadeIntensity_Internal(nint @this, float InCastDynamicShadowInCaveFadeIntensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBloomTint_Internal(nint @this, FColor NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBloomThreshold_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBloomScale_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBloomMaxBrightness_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAffectTranslucentLighting_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAffectDynamicIndirectLighting_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUsePointLightFallOffColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetToonPointLightFallOff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetToonIntensity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetLightToonColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ELightQualityType> __GetLightShadowQualityType_PC_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ELightQualityType> __GetLightQualityType_PC_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ELightQualityType> __GetLightQualityType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIgnoreLightVolumeDistanceCull_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCastDynamicShadowInCaveFadeIntensity_Internal(nint @this);

	static ULightComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.LightComponent");
	}

	protected ULightComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULightComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
