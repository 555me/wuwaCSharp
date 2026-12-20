#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI")]
[UnrealStructLayout(19216, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 19216)]
public class AKuroGlobalGI : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnKuroTickEditor_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnKuroTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnKuroStartUiScene_FunctionParams
	{
		[FieldOffset(0)]
		public FString InName;

		[FieldOffset(16)]
		public nint InUILevel;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnKuroStartUI_FunctionParams
	{
		[FieldOffset(0)]
		public FString InName;

		[FieldOffset(16)]
		public nint InUILevel;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnKuroSetRuntimeTime_FunctionParams
	{
		[FieldOffset(0)]
		public float CurrentTime;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature_NativeFunctionPtr;

	public static nint __OnForbidWeatherStateChangedDelegate__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_TickInEditor;

	internal static int __PropertyOffset_IsPersistentLevelGI;

	internal static int __PropertyOffset_bPostProcessVolumeChanged;

	internal static int __PropertyOffset_TickDeltaTime;

	internal static int __PropertyOffset_ViewLocation;

	internal static int __PropertyOffset_DisableGlobalGITransition;

	internal static int __PropertyOffset_DisableSkyBlendingSkip;

	internal static int __PropertyOffset_DisableFixedTimeState;

	internal static int __PropertyOffset_SunHorizonAngle;

	internal static int __PropertyOffset_SunVerticalAngle;

	internal static int __PropertyOffset_IsReversed;

	internal static int __PropertyOffset_ReverseZCenter;

	internal static int __PropertyOffset_bLockSceneLightVerticalAngle;

	internal static int __PropertyOffset_SceneLightVerticalAngleRange;

	internal static int __PropertyOffset_LerpPostProcessSetting;

	private FPostProcessSettings? _LerpPostProcessSetting;

	internal static int __PropertyOffset_bContrlTODTime;

	internal static int __PropertyOffset_bSeqControlClouds;

	internal static int __PropertyOffset_CurTimeAfterLerp;

	internal static int __PropertyOffset_LerpSunHorizonAngle;

	internal static int __PropertyOffset_LerpSunVerticalAngle;

	internal static int __PropertyOffset_GlobalWindSpeed;

	internal static int __PropertyOffset_GlobalWindSpeedWithoutTimeDilation;

	internal static int __PropertyOffset_GlobalWindPower;

	internal static int __PropertyOffset_GlobalTimeDilation;

	internal static int __PropertyOffset_GlobalWindForwardDrection;

	internal static int __PropertyOffset_WindTextureOffset;

	internal static int __PropertyOffset_bIsDayTime;

	internal static int __PropertyOffset_bDayNightEmssiveFactor;

	internal static int __PropertyOffset_DayNightEmssiveSmoothFactor;

	internal static int __PropertyOffset_TODNightLightLoadingTime;

	internal static int __PropertyOffset_TODDayLightLoadingTime;

	internal static int __PropertyOffset_TODEmssiveCloseLerpFade;

	internal static int __PropertyOffset_NowGlobalLightIntensity;

	internal static int __PropertyOffset_bRainAffectPointLight;

	internal static int __PropertyOffset_CharLightHorizontal;

	internal static int __PropertyOffset_CharDebugLightDirection;

	internal static int __PropertyOffset_CharDebugLightDirectionZero;

	internal static int __PropertyOffset_AtmosphereSunRotation;

	internal static int __PropertyOffset_AtmosphereSunForward;

	internal static int __PropertyOffset_AtmosphereMoonRotation;

	internal static int __PropertyOffset_AtmosphereMoonForward;

	internal static int __PropertyOffset_KuroViewCenterPlayerIndex;

	internal static int __PropertyOffset_KuroViewCenterHeightOffset;

	internal static int __PropertyOffset_bEnableCustomKuroViewCenter;

	internal static int __PropertyOffset_CustomKuroViewCenter;

	internal static int __PropertyOffset_CurrentKuroViewCenter;

	internal static int __PropertyOffset_KuroTrailSystemEnable;

	internal static int __PropertyOffset_KuroTrailNoiseTexutre;

	internal static int __PropertyOffset_UpdatePostProcessDataThreshold;

	internal static int __PropertyOffset_KuroSkyLightCubemap1;

	internal static int __PropertyOffset_KuroSkyLightCubemap2;

	internal static int __PropertyOffset_KuroSkyLightCubemap3;

	internal static int __PropertyOffset_KuroCubemapBlend12;

	internal static int __PropertyOffset_KuroCubemapBlend23;

	internal static int __PropertyOffset_KuroGlobalGIIndex;

	internal static int __PropertyOffset_GIID;

	internal static int __PropertyOffset_IsKuroInit;

	internal static int __PropertyOffset_GIMPC;

	internal static int __PropertyOffset_SkyVolumetricCloudMaskBlendRT;

	internal static int __PropertyOffset_SkyVolumetricCloudCurveAtlasBlendRT;

	internal static int __PropertyOffset_bPreviewSkyVolumetricCloudTextureBlendInEditor;

	internal static int __PropertyOffset_FogTime;

	private FKuroCurveFloat? _FogTime;

	internal static int __PropertyOffset_DefaultSunLensflareConfig;

	internal static int __PropertyOffset_StarsMat;

	internal static int __PropertyOffset_MilkyWayMat;

	internal static int __PropertyOffset_SkyBoxMat;

	internal static int __PropertyOffset_bPlayerInCave;

	internal static int __PropertyOffset_bPlayerInGrass;

	internal static int __PropertyOffset_bForbidWeather;

	internal static int __PropertyOffset_GlobalPointCloudStreamingDistance;

	internal static int __PropertyOffset_TODDataAsset;

	internal static int __PropertyOffset_CachedGISystem;

	internal static int __PropertyOffset_LightFunctionMaterialDynamic;

	internal static int __PropertyOffset_LightFunctionMIPerformance;

	internal static int __PropertyOffset_LightFunctionMIDefault;

	internal static int __PropertyOffset_VolumetricLightFunctionMI;

	internal static int __PropertyOffset_LastFrameGlobalFootstepMaterial;

	internal static int __PropertyOffset_FinalSkyEclipseWeight;

	internal static int __PropertyOffset_FinalSkyEclipseCoverage;

	internal static int __PropertyOffset_FinalSkyEclipseSunVisibility;

	internal static int __PropertyOffset_FinalSkyEclipseMoonOffsetX;

	internal static int __PropertyOffset_FinalSkyEclipseMoonOffsetY;

	internal static int __PropertyOffset_FinalRoughnessDensity;

	internal static int __PropertyOffset_FinalRainDensityValue;

	internal static int __PropertyOffset_FinalSnowCoverIntensityValue;

	internal static int __PropertyOffset_FinalRainGravityValue;

	internal static int __PropertyOffset_RainGravityStepSpeed;

	internal static int __PropertyOffset_TargetLightFunctionMap_Texture;

	internal static int __PropertyOffset_FinalLightFunctionMap_Texture;

	internal static int __PropertyOffset_TargetLightFunctionPerShadowMap_Texture;

	internal static int __PropertyOffset_FinalLightFunctionPerShadowMap_Texture;

	internal static int __PropertyOffset_TargetMilkyWayTexture;

	internal static int __PropertyOffset_FinalMilkyWayTexture;

	internal static int __PropertyOffset_TargetMilkyWayDistortionTexture;

	internal static int __PropertyOffset_FinalMilkyWayDistortionTexture;

	internal static int __PropertyOffset_TargetMilkyWayStarTexture;

	internal static int __PropertyOffset_FinalMilkyWayStarTexture;

	internal static int __PropertyOffset_bDisableWeatherTemporalLerp;

	public unsafe bool TickInEditor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_TickInEditor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_TickInEditor) = value;
		}
	}

	public unsafe bool IsPersistentLevelGI
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsPersistentLevelGI);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsPersistentLevelGI) = value;
		}
	}

	public unsafe bool bPostProcessVolumeChanged
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPostProcessVolumeChanged);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPostProcessVolumeChanged) = value;
		}
	}

	public unsafe float TickDeltaTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TickDeltaTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TickDeltaTime) = value;
		}
	}

	public unsafe FVector ViewLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ViewLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ViewLocation) = value;
		}
	}

	public unsafe bool DisableGlobalGITransition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableGlobalGITransition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableGlobalGITransition) = value;
		}
	}

	public unsafe bool DisableSkyBlendingSkip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableSkyBlendingSkip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableSkyBlendingSkip) = value;
		}
	}

	public unsafe bool DisableFixedTimeState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableFixedTimeState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableFixedTimeState) = value;
		}
	}

	public unsafe float SunHorizonAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SunHorizonAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SunHorizonAngle) = value;
		}
	}

	public unsafe float SunVerticalAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SunVerticalAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SunVerticalAngle) = value;
		}
	}

	public unsafe bool IsReversed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsReversed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsReversed) = value;
		}
	}

	public unsafe float ReverseZCenter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReverseZCenter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReverseZCenter) = value;
		}
	}

	public unsafe bool bLockSceneLightVerticalAngle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockSceneLightVerticalAngle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockSceneLightVerticalAngle) = value;
		}
	}

	public unsafe FVector2D SceneLightVerticalAngleRange
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_SceneLightVerticalAngleRange);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_SceneLightVerticalAngleRange) = value;
		}
	}

	public FPostProcessSettings LerpPostProcessSetting
	{
		get
		{
			FastCheckIsValid();
			return _LerpPostProcessSetting ?? (_LerpPostProcessSetting = new FPostProcessSettings(NativePtr + __PropertyOffset_LerpPostProcessSetting, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPostProcessSettings.StaticStruct(), NativePtr + __PropertyOffset_LerpPostProcessSetting, value.NativePtr);
		}
	}

	public unsafe bool bContrlTODTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bContrlTODTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bContrlTODTime) = value;
		}
	}

	public unsafe bool bSeqControlClouds
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSeqControlClouds);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSeqControlClouds) = value;
		}
	}

	public unsafe float CurTimeAfterLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurTimeAfterLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurTimeAfterLerp) = value;
		}
	}

	public unsafe float LerpSunHorizonAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LerpSunHorizonAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LerpSunHorizonAngle) = value;
		}
	}

	public unsafe float LerpSunVerticalAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LerpSunVerticalAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LerpSunVerticalAngle) = value;
		}
	}

	public unsafe float GlobalWindSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalWindSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalWindSpeed) = value;
		}
	}

	public unsafe float GlobalWindSpeedWithoutTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalWindSpeedWithoutTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalWindSpeedWithoutTimeDilation) = value;
		}
	}

	public unsafe float GlobalWindPower
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalWindPower);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalWindPower) = value;
		}
	}

	public unsafe float GlobalTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalTimeDilation) = value;
		}
	}

	public unsafe FVector GlobalWindForwardDrection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_GlobalWindForwardDrection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_GlobalWindForwardDrection) = value;
		}
	}

	public unsafe FVector WindTextureOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_WindTextureOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_WindTextureOffset) = value;
		}
	}

	public unsafe bool bIsDayTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsDayTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsDayTime) = value;
		}
	}

	public unsafe bool bDayNightEmssiveFactor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDayNightEmssiveFactor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDayNightEmssiveFactor) = value;
		}
	}

	public unsafe float DayNightEmssiveSmoothFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DayNightEmssiveSmoothFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DayNightEmssiveSmoothFactor) = value;
		}
	}

	public unsafe float TODNightLightLoadingTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TODNightLightLoadingTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TODNightLightLoadingTime) = value;
		}
	}

	public unsafe float TODDayLightLoadingTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TODDayLightLoadingTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TODDayLightLoadingTime) = value;
		}
	}

	public unsafe float TODEmssiveCloseLerpFade
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TODEmssiveCloseLerpFade);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TODEmssiveCloseLerpFade) = value;
		}
	}

	public unsafe float NowGlobalLightIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NowGlobalLightIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NowGlobalLightIntensity) = value;
		}
	}

	public unsafe bool bRainAffectPointLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRainAffectPointLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRainAffectPointLight) = value;
		}
	}

	public unsafe float CharLightHorizontal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharLightHorizontal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharLightHorizontal) = value;
		}
	}

	public unsafe FVector CharDebugLightDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CharDebugLightDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CharDebugLightDirection) = value;
		}
	}

	public unsafe FVector CharDebugLightDirectionZero
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CharDebugLightDirectionZero);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CharDebugLightDirectionZero) = value;
		}
	}

	public unsafe FRotator AtmosphereSunRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_AtmosphereSunRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_AtmosphereSunRotation) = value;
		}
	}

	public unsafe FVector AtmosphereSunForward
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AtmosphereSunForward);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AtmosphereSunForward) = value;
		}
	}

	public unsafe FRotator AtmosphereMoonRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_AtmosphereMoonRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_AtmosphereMoonRotation) = value;
		}
	}

	public unsafe FVector AtmosphereMoonForward
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AtmosphereMoonForward);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AtmosphereMoonForward) = value;
		}
	}

	public unsafe int KuroViewCenterPlayerIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroViewCenterPlayerIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroViewCenterPlayerIndex) = value;
		}
	}

	public unsafe float KuroViewCenterHeightOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroViewCenterHeightOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroViewCenterHeightOffset) = value;
		}
	}

	public unsafe bool bEnableCustomKuroViewCenter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCustomKuroViewCenter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCustomKuroViewCenter) = value;
		}
	}

	public unsafe FVector CustomKuroViewCenter
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CustomKuroViewCenter);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CustomKuroViewCenter) = value;
		}
	}

	public unsafe FVector CurrentKuroViewCenter
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CurrentKuroViewCenter);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CurrentKuroViewCenter) = value;
		}
	}

	public unsafe float KuroTrailSystemEnable
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroTrailSystemEnable);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroTrailSystemEnable) = value;
		}
	}

	public unsafe UTexture2D? KuroTrailNoiseTexutre
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_KuroTrailNoiseTexutre));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroTrailNoiseTexutre), value);
		}
	}

	public unsafe float UpdatePostProcessDataThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UpdatePostProcessDataThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UpdatePostProcessDataThreshold) = value;
		}
	}

	public unsafe UTextureCube? KuroSkyLightCubemap1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureCube>((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap1), value);
		}
	}

	public unsafe UTextureCube? KuroSkyLightCubemap2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureCube>((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap2), value);
		}
	}

	public unsafe UTextureCube? KuroSkyLightCubemap3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureCube>((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroSkyLightCubemap3), value);
		}
	}

	public unsafe float KuroCubemapBlend12
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroCubemapBlend12);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroCubemapBlend12) = value;
		}
	}

	public unsafe float KuroCubemapBlend23
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroCubemapBlend23);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroCubemapBlend23) = value;
		}
	}

	public unsafe int KuroGlobalGIIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroGlobalGIIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroGlobalGIIndex) = value;
		}
	}

	public unsafe int GIID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GIID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GIID) = value;
		}
	}

	public unsafe bool IsKuroInit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsKuroInit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsKuroInit) = value;
		}
	}

	public unsafe UMaterialParameterCollection? GIMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_GIMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GIMPC), value);
		}
	}

	public unsafe UTextureRenderTarget2D? SkyVolumetricCloudMaskBlendRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_SkyVolumetricCloudMaskBlendRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkyVolumetricCloudMaskBlendRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? SkyVolumetricCloudCurveAtlasBlendRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_SkyVolumetricCloudCurveAtlasBlendRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkyVolumetricCloudCurveAtlasBlendRT), value);
		}
	}

	public unsafe bool bPreviewSkyVolumetricCloudTextureBlendInEditor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPreviewSkyVolumetricCloudTextureBlendInEditor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPreviewSkyVolumetricCloudTextureBlendInEditor) = value;
		}
	}

	public FKuroCurveFloat FogTime
	{
		get
		{
			FastCheckIsValid();
			return _FogTime ?? (_FogTime = new FKuroCurveFloat(NativePtr + __PropertyOffset_FogTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_FogTime, value.NativePtr);
		}
	}

	public unsafe USunLensFlareConfig? DefaultSunLensflareConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USunLensFlareConfig>((void**)(NativePtr + __PropertyOffset_DefaultSunLensflareConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultSunLensflareConfig), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? StarsMat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_StarsMat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StarsMat), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MilkyWayMat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_MilkyWayMat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MilkyWayMat), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? SkyBoxMat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_SkyBoxMat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkyBoxMat), value);
		}
	}

	public unsafe bool bPlayerInCave
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayerInCave);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayerInCave) = value;
		}
	}

	public unsafe bool bPlayerInGrass
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayerInGrass);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayerInGrass) = value;
		}
	}

	public unsafe bool bForbidWeather
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForbidWeather);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForbidWeather) = value;
		}
	}

	public unsafe float GlobalPointCloudStreamingDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalPointCloudStreamingDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalPointCloudStreamingDistance) = value;
		}
	}

	public unsafe UKuroTODData? TODDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroTODData>((void**)(NativePtr + __PropertyOffset_TODDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TODDataAsset), value);
		}
	}

	public unsafe TWeakObjectPtr<UKuroGISystem> CachedGISystem
	{
		get
		{
			return *(TWeakObjectPtr<UKuroGISystem>*)(NativePtr + __PropertyOffset_CachedGISystem);
		}
		set
		{
			*(TWeakObjectPtr<UKuroGISystem>*)(NativePtr + __PropertyOffset_CachedGISystem) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? LightFunctionMaterialDynamic
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_LightFunctionMaterialDynamic));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LightFunctionMaterialDynamic), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? LightFunctionMIPerformance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_LightFunctionMIPerformance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LightFunctionMIPerformance), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? LightFunctionMIDefault
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_LightFunctionMIDefault));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LightFunctionMIDefault), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? VolumetricLightFunctionMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_VolumetricLightFunctionMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_VolumetricLightFunctionMI), value);
		}
	}

	public unsafe UPhysicalMaterial? LastFrameGlobalFootstepMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_LastFrameGlobalFootstepMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LastFrameGlobalFootstepMaterial), value);
		}
	}

	public unsafe float FinalSkyEclipseWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseWeight) = value;
		}
	}

	public unsafe float FinalSkyEclipseCoverage
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseCoverage);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseCoverage) = value;
		}
	}

	public unsafe float FinalSkyEclipseSunVisibility
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseSunVisibility);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseSunVisibility) = value;
		}
	}

	public unsafe float FinalSkyEclipseMoonOffsetX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseMoonOffsetX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseMoonOffsetX) = value;
		}
	}

	public unsafe float FinalSkyEclipseMoonOffsetY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseMoonOffsetY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSkyEclipseMoonOffsetY) = value;
		}
	}

	public unsafe float FinalRoughnessDensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalRoughnessDensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalRoughnessDensity) = value;
		}
	}

	public unsafe float FinalRainDensityValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalRainDensityValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalRainDensityValue) = value;
		}
	}

	public unsafe float FinalSnowCoverIntensityValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalSnowCoverIntensityValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalSnowCoverIntensityValue) = value;
		}
	}

	public unsafe float FinalRainGravityValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FinalRainGravityValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FinalRainGravityValue) = value;
		}
	}

	public unsafe float RainGravityStepSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RainGravityStepSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RainGravityStepSpeed) = value;
		}
	}

	public unsafe UTexture? TargetLightFunctionMap_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_TargetLightFunctionMap_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetLightFunctionMap_Texture), value);
		}
	}

	public unsafe UTexture? FinalLightFunctionMap_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_FinalLightFunctionMap_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FinalLightFunctionMap_Texture), value);
		}
	}

	public unsafe UTexture? TargetLightFunctionPerShadowMap_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_TargetLightFunctionPerShadowMap_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetLightFunctionPerShadowMap_Texture), value);
		}
	}

	public unsafe UTexture? FinalLightFunctionPerShadowMap_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_FinalLightFunctionPerShadowMap_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FinalLightFunctionPerShadowMap_Texture), value);
		}
	}

	public unsafe UTexture? TargetMilkyWayTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_TargetMilkyWayTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetMilkyWayTexture), value);
		}
	}

	public unsafe UTexture? FinalMilkyWayTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_FinalMilkyWayTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FinalMilkyWayTexture), value);
		}
	}

	public unsafe UTexture? TargetMilkyWayDistortionTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_TargetMilkyWayDistortionTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetMilkyWayDistortionTexture), value);
		}
	}

	public unsafe UTexture? FinalMilkyWayDistortionTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_FinalMilkyWayDistortionTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FinalMilkyWayDistortionTexture), value);
		}
	}

	public unsafe UTexture? TargetMilkyWayStarTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_TargetMilkyWayStarTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetMilkyWayStarTexture), value);
		}
	}

	public unsafe UTexture? FinalMilkyWayStarTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_FinalMilkyWayStarTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FinalMilkyWayStarTexture), value);
		}
	}

	public unsafe bool bDisableWeatherTemporalLerp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisableWeatherTemporalLerp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisableWeatherTemporalLerp) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroGlobalGI()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroGlobalGI(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateTODData(UObject? WorldContextObject, FVector WorldPosition, float TimeSecnod)
	{
		__UpdateTODData_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, WorldPosition, TimeSecnod);
	}

	public void UpdatePostProcessSettingData(UObject? WorldContextObject, float CurTime, bool bSkipLerpData = false, bool bEnableLumen = false)
	{
		__UpdatePostProcessSettingData_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, CurTime, bSkipLerpData, bEnableLumen);
	}

	public void UpdateKuroTrailSystem(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__UpdateKuroTrailSystem_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void UpdateCharPosition(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__UpdateCharPosition_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void UpdateCharLightHorizontal(UObject? WorldContextObject, in FRotator SceneLightRot, UMaterialParameterCollection? Collection, bool bDebugCharLightHorizontal = false, float DebugCharLightHorizontal = 0f, float DebugCharLightVertical = 0f)
	{
		__UpdateCharLightHorizontal_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, in SceneLightRot, Collection?.NativePtr ?? IntPtr.Zero, bDebugCharLightHorizontal, DebugCharLightHorizontal, DebugCharLightVertical);
	}

	public void UpdateAndApplyWind(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__UpdateAndApplyWind_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void UpdateAndApplyWeather()
	{
		__UpdateAndApplyWeather_Internal(NativePtr);
	}

	public void TickWeatherTransitionData(float DeltaTime)
	{
		__TickWeatherTransitionData_Internal(NativePtr, DeltaTime);
	}

	public void TickSkyEclipseTransition(float DeltaTime)
	{
		__TickSkyEclipseTransition_Internal(NativePtr, DeltaTime);
	}

	public void SetSunLensflareEnabled(bool bEnable)
	{
		__SetSunLensflareEnabled_Internal(NativePtr, bEnable);
	}

	public void SetSkyArtGradient(UMeshComponent? MeshComponentRefObj)
	{
		__SetSkyArtGradient_Internal(NativePtr, MeshComponentRefObj?.NativePtr ?? IntPtr.Zero);
	}

	public void SetGlobalTimeDilation(float TimeDilation)
	{
		__SetGlobalTimeDilation_Internal(NativePtr, TimeDilation);
	}

	public void SetGITime(float Time)
	{
		__SetGITime_Internal(NativePtr, Time);
	}

	public void RefreshSkyVolumetricCloudTextureBlendPreview()
	{
		__RefreshSkyVolumetricCloudTextureBlendPreview_Internal(NativePtr);
	}

	public virtual void OnPostProcessCustomTagsUpdated()
	{
		__OnPostProcessCustomTagsUpdated_Internal(NativePtr);
	}

	public virtual void OnKuroTickEditor(float DeltaTime)
	{
		__OnKuroTickEditor_Internal(NativePtr, DeltaTime);
	}

	public virtual void OnKuroTick(float DeltaTime)
	{
		__OnKuroTick_Internal(NativePtr, DeltaTime);
	}

	public unsafe virtual void OnKuroStartUiScene(string InName, ULevel? InUILevel)
	{
		FString InName2 = FString.AllocTemp(InName);
		__OnKuroStartUiScene_Internal(NativePtr, in InName2, InUILevel?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InName2);
	}

	public unsafe virtual void OnKuroStartUI(string InName, ULevel? InUILevel)
	{
		FString InName2 = FString.AllocTemp(InName);
		__OnKuroStartUI_Internal(NativePtr, in InName2, InUILevel?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InName2);
	}

	public virtual void OnKuroSetRuntimeTime(float CurrentTime)
	{
		__OnKuroSetRuntimeTime_Internal(NativePtr, CurrentTime);
	}

	public virtual void OnKuroRuntimeDestroy()
	{
		__OnKuroRuntimeDestroy_Internal(NativePtr);
	}

	public virtual void OnKuroInit()
	{
		__OnKuroInit_Internal(NativePtr);
	}

	public virtual void OnKuroEndUiScene()
	{
		__OnKuroEndUiScene_Internal(NativePtr);
	}

	public virtual void OnKuroEndUI()
	{
		__OnKuroEndUI_Internal(NativePtr);
	}

	public bool K2_IsInPersistentLevel()
	{
		return __K2_IsInPersistentLevel_Internal(NativePtr);
	}

	public UTextureRenderTarget2D? GetSkyVolumetricCloudMaskBlendRT()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__GetSkyVolumetricCloudMaskBlendRT_Internal(NativePtr));
	}

	public UTextureRenderTarget2D? GetSkyVolumetricCloudCurveAtlasBlendRT()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__GetSkyVolumetricCloudCurveAtlasBlendRT_Internal(NativePtr));
	}

	public float GetPostProcessVolumeWeight(AKuroPostProcessVolume? InPostProcessVolume)
	{
		return __GetPostProcessVolumeWeight_Internal(NativePtr, InPostProcessVolume?.NativePtr ?? IntPtr.Zero);
	}

	public float GetGITime()
	{
		return __GetGITime_Internal(NativePtr);
	}

	public UKuroGISystem? GetCachedGISystem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroGISystem>(__GetCachedGISystem_Internal(NativePtr));
	}

	public void ClearLensflare()
	{
		__ClearLensflare_Internal(NativePtr);
	}

	public unsafe void CalLightDirectionWithLimit(float Time, float LightAngleLimit, ref FRotator LightRotation)
	{
		fixed (FRotator* ptr = &LightRotation)
		{
			void* ptr2 = ptr;
			__CalLightDirectionWithLimit_Internal(NativePtr, Time, LightAngleLimit, ref LightRotation);
		}
	}

	public float CalcTODTimeFactor(float StartTime, float EndTime, float CurrTime)
	{
		return __CalcTODTimeFactor_Internal(NativePtr, StartTime, EndTime, CurrTime);
	}

	public static void BindEventGlobalFootstepMaterialUpdate(FOnGlobalFootstepMaterialUpdateDelegate? InDelegate)
	{
		__BindEventGlobalFootstepMaterialUpdate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static void BindEventForbidWeatherStateChanged(FOnForbidWeatherStateChangedDelegate? InDelegate)
	{
		__BindEventForbidWeatherStateChanged_Internal(InDelegate?.NativePtr ?? 0);
	}

	public void ApplyStarsParameters(UMaterialInstance? StarMaterial, UStaticMeshComponent? StarMeshComponent, float Time, UMaterialInstance? StarMaterial_V2)
	{
		__ApplyStarsParameters_Internal(NativePtr, StarMaterial?.NativePtr ?? IntPtr.Zero, StarMeshComponent?.NativePtr ?? IntPtr.Zero, Time, StarMaterial_V2?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplySkyVolumetricCloudTextureBlend()
	{
		__ApplySkyVolumetricCloudTextureBlend_Internal(NativePtr);
	}

	public void ApplySkyVolumetricCloudMPC(UMaterialParameterCollection? MPC)
	{
		__ApplySkyVolumetricCloudMPC_Internal(NativePtr, MPC?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplySkyEffectsParameters(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__ApplySkyEffectsParameters_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplySkyEclipse(UMeshComponent? SkyMesh)
	{
		__ApplySkyEclipse_Internal(NativePtr, SkyMesh?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplySkyBoxSetting(UObject? WorldContextObject, UMaterialParameterCollection? Collection, UMaterialInstance? SkyBoxMaterial, UStaticMeshComponent? SkyBoxMeshComponent, float Time)
	{
		__ApplySkyBoxSetting_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, SkyBoxMaterial?.NativePtr ?? IntPtr.Zero, SkyBoxMeshComponent?.NativePtr ?? IntPtr.Zero, Time);
	}

	public void ApplyMultipleLayerSkySetting(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__ApplyMultipleLayerSkySetting_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyMilkyWayParameters(UMaterialInstance? MilkyWayMaterial, UStaticMeshComponent? MilkyWayMeshComponent, float Time)
	{
		__ApplyMilkyWayParameters_Internal(NativePtr, MilkyWayMaterial?.NativePtr ?? IntPtr.Zero, MilkyWayMeshComponent?.NativePtr ?? IntPtr.Zero, Time);
	}

	public void ApplyMeshBlend()
	{
		__ApplyMeshBlend_Internal(NativePtr);
	}

	public void ApplyLensflare(float DeltaTime, in FVector SunForward, UMaterialParameterCollection? Collection)
	{
		__ApplyLensflare_Internal(NativePtr, DeltaTime, in SunForward, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyKuroOceanMPC(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__ApplyKuroOceanMPC_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyGodRay(UPostProcessComponent? PostProcessVolume, UMaterialParameterCollection? Collection)
	{
		__ApplyGodRay_Internal(NativePtr, PostProcessVolume?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyGlobalShaderParameters(UObject? WorldContextObject, UMaterialParameterCollection? Collection)
	{
		__ApplyGlobalShaderParameters_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyGlobalGIRenderQuality()
	{
		__ApplyGlobalGIRenderQuality_Internal(NativePtr);
	}

	public void ApplyGIMPC()
	{
		__ApplyGIMPC_Internal(NativePtr);
	}

	public void ApplyExtendedMPCs()
	{
		__ApplyExtendedMPCs_Internal(NativePtr);
	}

	public void ApplyEffectMisc()
	{
		__ApplyEffectMisc_Internal(NativePtr);
	}

	public void ApplyClusteredStuff()
	{
		__ApplyClusteredStuff_Internal(NativePtr);
	}

	public void ApplyCloudCardSetting(UObject? WorldContextObject, UMaterialParameterCollection? Collection, bool bEnableLumen)
	{
		__ApplyCloudCardSetting_Internal(NativePtr, WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, bEnableLumen);
	}

	public void ApplyAndUpdateDayNightDataLayer(float TimeOfDay, float TODLightLoadingWait = 5f)
	{
		__ApplyAndUpdateDayNightDataLayer_Internal(NativePtr, TimeOfDay, TODLightLoadingWait);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateTODData_Internal(nint @this, nint WorldContextObject, FVector WorldPosition, float TimeSecnod);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdatePostProcessSettingData_Internal(nint @this, nint WorldContextObject, float CurTime, bool bSkipLerpData, bool bEnableLumen);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateKuroTrailSystem_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCharPosition_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCharLightHorizontal_Internal(nint @this, nint WorldContextObject, in FRotator SceneLightRot, nint Collection, bool bDebugCharLightHorizontal, float DebugCharLightHorizontal, float DebugCharLightVertical);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateAndApplyWind_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateAndApplyWeather_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickWeatherTransitionData_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickSkyEclipseTransition_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSunLensflareEnabled_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkyArtGradient_Internal(nint @this, nint MeshComponentRefObj);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalTimeDilation_Internal(nint @this, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGITime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshSkyVolumetricCloudTextureBlendPreview_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPostProcessCustomTagsUpdated_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroTickEditor_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroTick_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroStartUiScene_Internal(nint @this, in FString InName, nint InUILevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroStartUI_Internal(nint @this, in FString InName, nint InUILevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroSetRuntimeTime_Internal(nint @this, float CurrentTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroRuntimeDestroy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroEndUiScene_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnKuroEndUI_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsInPersistentLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkyVolumetricCloudMaskBlendRT_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkyVolumetricCloudCurveAtlasBlendRT_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPostProcessVolumeWeight_Internal(nint @this, nint InPostProcessVolume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGITime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCachedGISystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearLensflare_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalLightDirectionWithLimit_Internal(nint @this, float Time, float LightAngleLimit, ref FRotator LightRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __CalcTODTimeFactor_Internal(nint @this, float StartTime, float EndTime, float CurrTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindEventGlobalFootstepMaterialUpdate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindEventForbidWeatherStateChanged_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyStarsParameters_Internal(nint @this, nint StarMaterial, nint StarMeshComponent, float Time, nint StarMaterial_V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySkyVolumetricCloudTextureBlend_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySkyVolumetricCloudMPC_Internal(nint @this, nint MPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySkyEffectsParameters_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySkyEclipse_Internal(nint @this, nint SkyMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySkyBoxSetting_Internal(nint @this, nint WorldContextObject, nint Collection, nint SkyBoxMaterial, nint SkyBoxMeshComponent, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyMultipleLayerSkySetting_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyMilkyWayParameters_Internal(nint @this, nint MilkyWayMaterial, nint MilkyWayMeshComponent, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyMeshBlend_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyLensflare_Internal(nint @this, float DeltaTime, in FVector SunForward, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyKuroOceanMPC_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyGodRay_Internal(nint @this, nint PostProcessVolume, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyGlobalShaderParameters_Internal(nint @this, nint WorldContextObject, nint Collection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyGlobalGIRenderQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyGIMPC_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyExtendedMPCs_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEffectMisc_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyClusteredStuff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyCloudCardSetting_Internal(nint @this, nint WorldContextObject, nint Collection, bool bEnableLumen);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyAndUpdateDayNightDataLayer_Internal(nint @this, float TimeOfDay, float TODLightLoadingWait);

	static AKuroGlobalGI()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI");
	}

	protected AKuroGlobalGI(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
