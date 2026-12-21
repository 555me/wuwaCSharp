using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.GI.NewCloud.BP;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.GI;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/GI/BP_GlobalGI.BP_GlobalGI_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GlobalGI_C : AKuroGlobalGI, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __UpdateTimeOnce_FunctionParams
	{
		[FieldOffset(0)]
		public float OverrideTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetMilkyWayDMI_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMIRet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetParallaxCorrectCachedCrossFadeShadowDirection_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __GetTODCharacterLighting_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor mainLight;

		[FieldOffset(16)]
		public float mainLightIntensity;

		[FieldOffset(20)]
		public FLinearColor skyLight;

		[FieldOffset(36)]
		public float skyLightIntensity;

		[FieldOffset(40)]
		public FLinearColor FrontSideLight;

		[FieldOffset(56)]
		public FLinearColor BackSideLight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetParallaxCorrectCachedShadowDirection_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 108)]
	protected ref struct __Clamp_Luminance_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor InColor;

		[FieldOffset(16)]
		public float Min;

		[FieldOffset(20)]
		public float Max;

		[FieldOffset(24)]
		public FLinearColor __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __EulerToForward_FunctionParams
	{
		[FieldOffset(0)]
		public float Pitch;

		[FieldOffset(4)]
		public float Yaw;

		[FieldOffset(8)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetStarsDMI_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMIRet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSkyboxDMI_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMIRet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __Set_All_Components_States_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetLightDirectionFromVH_FunctionParams
	{
		[FieldOffset(0)]
		public float Vertical;

		[FieldOffset(4)]
		public float Horizontal;

		[FieldOffset(8)]
		public FRotator Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetViewLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVector WorldPosition;

		[FieldOffset(12)]
		public bool Suc;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __CalculateLightDirectionWithLimit_FunctionParams
	{
		[FieldOffset(0)]
		public float V;

		[FieldOffset(4)]
		public float H;

		[FieldOffset(8)]
		public float Time;

		[FieldOffset(12)]
		public FRotator NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __CalculateLightDirection_FunctionParams
	{
		[FieldOffset(0)]
		public float Vertical;

		[FieldOffset(4)]
		public float Horizontal;

		[FieldOffset(8)]
		public float Time;

		[FieldOffset(12)]
		public FRotator NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Get_Scene_Light_Direction_FunctionParams
	{
		[FieldOffset(0)]
		public FVector LightDir;
	}

	[StructLayout(LayoutKind.Explicit, Size = 52)]
	protected ref struct __Get2SkyboxLerpWeight_FunctionParams
	{
		[FieldOffset(0)]
		public float startSetting;

		[FieldOffset(4)]
		public float EndSetting;

		[FieldOffset(8)]
		public float CurrentTime;

		[FieldOffset(12)]
		public float Weight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateGIData_FunctionParams
	{
		[FieldOffset(0)]
		public bool Skip_Lerp_Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GI_UpdateSceneUI_FunctionParams
	{
		[FieldOffset(0)]
		public bool Active;
	}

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

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnKuroSetRuntimeTime_FunctionParams
	{
		[FieldOffset(0)]
		public float CurrentTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnKuroStartUiScene_FunctionParams
	{
		[FieldOffset(0)]
		public FString InName;

		[FieldOffset(16)]
		public nint InUILevel;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/GI/BP_GlobalGI.BP_GlobalGI_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnUISceneActiveChanged__DelegateSignature_NativeFunctionPtr;

	public static nint __CallCloudChange__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_KuroDynamicSky;

	internal static int __PropertyOffset_ToonBaseFFTPost;

	internal static int __PropertyOffset_GodRayPostVolume;

	internal static int __PropertyOffset_KuroVolumeCloudGlobal;

	internal static int __PropertyOffset_RainOverrider;

	internal static int __PropertyOffset_CloudOcean;

	internal static int __PropertyOffset_SM_MilkyWay;

	internal static int __PropertyOffset_GlobalUiScenePostProcess;

	internal static int __PropertyOffset_ImposterManager;

	internal static int __PropertyOffset_SM_Com_Roc_01AS6;

	internal static int __PropertyOffset_SM_Com_Roc_01AS5;

	internal static int __PropertyOffset_SM_Com_Roc_01AS4;

	internal static int __PropertyOffset_SM_Com_Roc_01AS3;

	internal static int __PropertyOffset_SM_Com_Roc_01AS2;

	internal static int __PropertyOffset_SM_Com_Roc_01AS1;

	internal static int __PropertyOffset_SM_Com_Roc_01AS;

	internal static int __PropertyOffset_LUTPostProcess;

	internal static int __PropertyOffset_SM_Stars;

	internal static int __PropertyOffset_Skybox;

	internal static int __PropertyOffset_GlobalPostProcessVolume;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_CharacterLightHorizontal;

	internal static int __PropertyOffset_CurrTimeOfDay;

	internal static int __PropertyOffset_EnableTODCycle;

	internal static int __PropertyOffset_PauseTOD;

	internal static int __PropertyOffset_编辑器下更新;

	internal static int __PropertyOffset_TODCycleTime;

	internal static int __PropertyOffset_SenenDirLightRot;

	internal static int __PropertyOffset_MainLightAngleLimit;

	internal static int __PropertyOffset_IsGIEnable;

	internal static int __PropertyOffset_使用随机的昼夜循环天气组;

	internal static int __PropertyOffset_当前的天气组索引值;

	internal static int __PropertyOffset_太阳颜色;

	internal static int __PropertyOffset_SunLightExistTime;

	private TArray<FVector2D>? _SunLightExistTime;

	internal static int __PropertyOffset_MoonLightExistTime;

	private TArray<FVector2D>? _MoonLightExistTime;

	internal static int __PropertyOffset_运行时自动开始循环;

	internal static int __PropertyOffset_UISceneRendering;

	internal static int __PropertyOffset_IsRootGI;

	internal static int __PropertyOffset_DEBUG_使用角色预览方向光;

	internal static int __PropertyOffset_DEBUG_角色预览方向光方向;

	internal static int __PropertyOffset_TotalDaysElapsed;

	internal static int __PropertyOffset_MoonFade;

	internal static int __PropertyOffset_MoonVisibleTime;

	internal static int __PropertyOffset_编辑器下关闭LensFlare;

	internal static int __PropertyOffset_关闭雾效;

	internal static int __PropertyOffset_RuntimeTimeEnable;

	internal static int __PropertyOffset_MainLightTickSecond;

	internal static int __PropertyOffset_MainLightTickCounter;

	internal static int __PropertyOffset_ForceUpdateMainLightDir;

	internal static int __PropertyOffset_WindDir;

	internal static int __PropertyOffset_使用临时雾效;

	internal static int __PropertyOffset_TempFogMaterial;

	internal static int __PropertyOffset_TempFogDMI;

	internal static int __PropertyOffset_SkyboxMaterial;

	internal static int __PropertyOffset_SunDiscColor;

	internal static int __PropertyOffset_SunScatterColor;

	internal static int __PropertyOffset_SunSize;

	internal static int __PropertyOffset_MoonDiscColor;

	internal static int __PropertyOffset_MoonScatterColor;

	internal static int __PropertyOffset_MoonSize;

	internal static int __PropertyOffset_HorizonColor;

	internal static int __PropertyOffset_HorizonFalloff;

	internal static int __PropertyOffset_ZenithColor;

	internal static int __PropertyOffset_ExtremWeatherWeight;

	internal static int __PropertyOffset_ST_TopColor;

	internal static int __PropertyOffset_ST_DomeColorTint;

	internal static int __PropertyOffset_ST_TopWidth;

	internal static int __PropertyOffset_CharMainLightCurve;

	internal static int __PropertyOffset_CharSkyLightCurve;

	internal static int __PropertyOffset_UseCharCustomLighting;

	internal static int __PropertyOffset_CharAmbientColor;

	internal static int __PropertyOffset_CharSkinAmbientColor;

	internal static int __PropertyOffset_CharShadowCurve;

	internal static int __PropertyOffset_LightFunctionMaterial;

	internal static int __PropertyOffset_LightFunctionIntensity;

	internal static int __PropertyOffset_LightFunctionDMI;

	internal static int __PropertyOffset_DEBUG开启无音区特殊地表;

	internal static int __PropertyOffset_LensFlareMI;

	internal static int __PropertyOffset_LensFlareDMI;

	internal static int __PropertyOffset_MobileLensFlareMI_Ghost;

	internal static int __PropertyOffset_Nadir_Color;

	internal static int __PropertyOffset_Nadir_Falloff;

	internal static int __PropertyOffset_Sun_Scatter_Size;

	internal static int __PropertyOffset_Moon_Scatter_Size;

	internal static int __PropertyOffset_StarsMaterial;

	internal static int __PropertyOffset_MainDirectionLightUpdateThreshold_Mobile;

	internal static int __PropertyOffset_MainDirectionLightUpdateThreshold;

	internal static int __PropertyOffset_GlobalWindDirection;

	internal static int __PropertyOffset_GlobalWindRightDirection;

	internal static int __PropertyOffset_DEBUG无音区特殊地表强度;

	internal static int __PropertyOffset_RealTimeOfDay;

	internal static int __PropertyOffset_DynamicCloudsActor;

	internal static int __PropertyOffset_RainDensityChangeSpeed;

	internal static int __PropertyOffset_RainDensity;

	internal static int __PropertyOffset_SnowDensity;

	internal static int __PropertyOffset_RainGravity;

	internal static int __PropertyOffset_RainGravityChangeSpeed;

	internal static int __PropertyOffset_RainWindPower;

	internal static int __PropertyOffset_RainWindPowerChangeSpeed;

	internal static int __PropertyOffset_CanSpawnEffect;

	internal static int __PropertyOffset_FinalSnowDensity;

	internal static int __PropertyOffset_FinalRainDensity;

	internal static int __PropertyOffset_FinalRainGravity;

	internal static int __PropertyOffset_DefaultSkyLightShadowSupplement;

	internal static int __PropertyOffset_DefaultSkyLightReflectionAddIntensity;

	internal static int __PropertyOffset_MobileLensFlareMI_Halo;

	internal static int __PropertyOffset_MobileLensFlareDMI_Ghost;

	internal static int __PropertyOffset_MobileLensFlareDMI_Halo;

	internal static int __PropertyOffset_HeightMapTexture;

	internal static int __PropertyOffset_HeightMapUpdated;

	internal static int __PropertyOffset_SunLightDirection;

	internal static int __PropertyOffset_IsComponentsEnable;

	internal static int __PropertyOffset_Last_LightFunction_Map;

	internal static int __PropertyOffset_InitLightFunctionMap;

	internal static int __PropertyOffset_TODLightLoadingWait;

	internal static int __PropertyOffset_DayLightLoadingTime;

	internal static int __PropertyOffset_NightLightLoadingTime;

	internal static int __PropertyOffset_ComputeLightGridSkipFrames;

	internal static int __PropertyOffset_MilkyWayMaterial;

	internal static int __PropertyOffset_使用主角位置;

	internal static int __PropertyOffset_DEBUG_角色预览方向光垂直方向;

	internal static int __PropertyOffset_FogTImeControl;

	private FKuroCurveFloat? _FogTImeControl;

	internal static int __PropertyOffset_Is_Editor_Update;

	internal static int __PropertyOffset_EnableImposterUpdate;

	internal static int __PropertyOffset_Clouds_Change_CD;

	internal static int __PropertyOffset_Clouds_Change_Time;

	internal static int __PropertyOffset_Clouds_Change_Time_0;

	internal static int __PropertyOffset_启用时间参数写入;

	internal static int __PropertyOffset_UINeedLerpData;

	internal static int __PropertyOffset_bEnableLumen;

	internal static int __PropertyOffset_LightFunctionMaterial_seq;

	internal static int __PropertyOffset_Override_Cloud_Rotation;

	internal static int __PropertyOffset_Sequence_Cloud_Time_Control;

	internal static int __PropertyOffset_Sequence_Cloud_Time_Offset;

	internal static int __PropertyOffset_VolumetricLightFunctionMaterial;

	internal static int __PropertyOffset_PerformanceLightExist;

	internal static int __PropertyOffset_bEnableAutoExposure;

	internal static int __PropertyOffset_PerformanceLightExist_MP4;

	internal static int __PropertyOffset_BPScreenFilter;

	internal static int __PropertyOffset_Star_Material_V2;

	internal static int __PropertyOffset_bCurrentPC;

	internal static int __PropertyOffset_bSetDailyRandom;

	internal static int __PropertyOffset_FrozenMaterial;

	internal static int __PropertyOffset_FrozenDMI;

	internal static int __PropertyOffset_TimeTotal;

	internal static int __PropertyOffset_ChangeFrozen;

	internal static int __PropertyOffset_Ini;

	internal static int __PropertyOffset_NeedDissolve;

	internal static int __PropertyOffset_Change_Speed;

	internal static int __PropertyOffset_CloudControlDoOnce;

	internal static int __PropertyOffset_CommandToolStartArray;

	private TArray<string>? _CommandToolStartArray;

	internal static int __PropertyOffset_CommandToolEndArray;

	private TArray<string>? _CommandToolEndArray;

	internal static int __PropertyOffset_CommandToolOriginalValueArray;

	private TArray<float>? _CommandToolOriginalValueArray;

	internal static int __PropertyOffset_NeedResetActor;

	internal static int __PropertyOffset_NeedRunEndCommand;

	internal static int __PropertyOffset_CloudsCD;

	internal static int __PropertyOffset_UpdateSkylightBlendNum;

	internal static int __PropertyOffset_EnableSetSkyBlendingSkipCVar;

	internal static int __PropertyOffset_DoOnceSetSkyBlendingSkipCVar;

	internal static int __PropertyOffset_bEnableUpdateTimeTick;

	internal static int __PropertyOffset_FilmLookMaterialReference;

	internal static int __PropertyOffset_FilmLookLUTReferences;

	private TArray<UTexture2D>? _FilmLookLUTReferences;

	internal static int __PropertyOffset_PopUpDecalsClass;

	internal static int __PropertyOffset_OnUISceneActiveChanged;

	private OnUISceneActiveChanged? _OnUISceneActiveChanged;

	internal static int __PropertyOffset_bUISceneActive;

	internal static int __PropertyOffset_bMeshBlendSuppressedByQuality;

	private static nint __UpdateEclipse_NativeFunctionPtr;

	private static nint __UpdateTimeOnce_NativeFunctionPtr;

	private static nint __UodateSkylightBlendTick_NativeFunctionPtr;

	private static nint __UpdateVolumeCloudGodRay_NativeFunctionPtr;

	private static nint __OnGlobalGITick_NativeFunctionPtr;

	private static nint __UpdateMeshBlend_NativeFunctionPtr;

	private static nint __ToggleShowDynamicSkyPlatform_NativeFunctionPtr;

	private static nint __UpadteVolumertricCloud_NativeFunctionPtr;

	private static nint __UpdateCharacterRootPos_NativeFunctionPtr;

	private static nint __Set_GIControlParamToGlobalShaderParam_NativeFunctionPtr;

	private static nint __UpdateOriginSkyAtmosphere_NativeFunctionPtr;

	private static nint __UpdateVolumeCloudLightWeight_NativeFunctionPtr;

	private static nint __IsPerformanceLightExist_NativeFunctionPtr;

	private static nint __UpdateOcean_NativeFunctionPtr;

	private static nint __UpdateFrozen_NativeFunctionPtr;

	private static nint __UpdateEditor_NativeFunctionPtr;

	private static nint __UpdateBigWorld_NativeFunctionPtr;

	private static nint __GetMilkyWayDMI_NativeFunctionPtr;

	private static nint __updateLightFunctions_NativeFunctionPtr;

	private static nint __GetParallaxCorrectCachedCrossFadeShadowDirection_NativeFunctionPtr;

	private static nint __GetTODCharacterLighting_NativeFunctionPtr;

	private static nint __GetParallaxCorrectCachedShadowDirection_NativeFunctionPtr;

	private static nint __Clamp_Luminance_NativeFunctionPtr;

	private static nint __EulerToForward_NativeFunctionPtr;

	private static nint __Update_Dynamic_Clouds_NativeFunctionPtr;

	private static nint __GetStarsDMI_NativeFunctionPtr;

	private static nint __UpdateClusteredStuff_NativeFunctionPtr;

	private static nint __GetSkyboxDMI_NativeFunctionPtr;

	private static nint __UpdateSkybox_NativeFunctionPtr;

	private static nint __Update_Misc_NativeFunctionPtr;

	private static nint __UpdateFlowmapSkybox_NativeFunctionPtr;

	private static nint __申时_NativeFunctionPtr;

	private static nint __下午_NativeFunctionPtr;

	private static nint __上午_NativeFunctionPtr;

	private static nint __辰时_NativeFunctionPtr;

	private static nint __Update_Day_Night_Data_Layer_NativeFunctionPtr;

	private static nint __夜晚_NativeFunctionPtr;

	private static nint __夜晚到清晨_NativeFunctionPtr;

	private static nint __黄昏到夜晚_NativeFunctionPtr;

	private static nint __黄昏_NativeFunctionPtr;

	private static nint __中午_NativeFunctionPtr;

	private static nint __清晨_NativeFunctionPtr;

	private static nint __UpdateSkyDome_NativeFunctionPtr;

	private static nint __InitGI_NativeFunctionPtr;

	private static nint __Set_All_Components_States_NativeFunctionPtr;

	private static nint __UpdateLightShaft_NativeFunctionPtr;

	private static nint __GetLightDirectionFromVH_NativeFunctionPtr;

	private static nint __UpdatePostProcessVolume_NativeFunctionPtr;

	private static nint __UpdateLightParameters_NativeFunctionPtr;

	private static nint __Update_Light_Direction_NativeFunctionPtr;

	private static nint __Update_Main_Light_NativeFunctionPtr;

	private static nint __Update_UI_Env_NativeFunctionPtr;

	private static nint __UpdateTime_NativeFunctionPtr;

	private static nint __GetViewLocation_NativeFunctionPtr;

	private static nint __InitFeature_NativeFunctionPtr;

	private static nint __CalculateLightDirectionWithLimit_NativeFunctionPtr;

	private static nint __CalculateLightDirection_NativeFunctionPtr;

	private static nint __UpdateAtmosphere_NativeFunctionPtr;

	private static nint __UpdateSkyLight_NativeFunctionPtr;

	private static nint __Get_Scene_Light_Direction_NativeFunctionPtr;

	private static nint __InitGICompoemnt_NativeFunctionPtr;

	private static nint __InitMaterials_NativeFunctionPtr;

	private static nint __UpdateWind_NativeFunctionPtr;

	private static nint __Get2SkyboxLerpWeight_NativeFunctionPtr;

	private static nint __Update_Env_NativeFunctionPtr;

	private static nint __UpdateFog_NativeFunctionPtr;

	private static nint __UpdateGIData_NativeFunctionPtr;

	private static nint __UpdateCharacterGI_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __GI_UpdateSceneUI_NativeFunctionPtr;

	private static nint __OnKuroTickEditor_NativeFunctionPtr;

	private static nint __OnKuroTick_NativeFunctionPtr;

	private static nint __OnKuroInit_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __OnKuroRuntimeDestroy_NativeFunctionPtr;

	private static nint __OnKuroSetRuntimeTime_NativeFunctionPtr;

	private static nint __OnKuroStartUiScene_NativeFunctionPtr;

	private static nint __OnKuroEndUiScene_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe UChildActorComponent? KuroDynamicSky
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroDynamicSky));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroDynamicSky), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroPostProcessComponent? ToonBaseFFTPost
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonBaseFFTPost));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonBaseFFTPost), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPostProcessComponent? GodRayPostVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GodRayPostVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GodRayPostVolume), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? KuroVolumeCloudGlobal
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroVolumeCloudGlobal));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroVolumeCloudGlobal), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? RainOverrider
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RainOverrider));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RainOverrider), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? CloudOcean
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudOcean));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudOcean), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_MilkyWay
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_MilkyWay));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_MilkyWay), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroPostProcessComponent? GlobalUiScenePostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalUiScenePostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalUiScenePostProcess), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? ImposterManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ImposterManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ImposterManager), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS6
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS6));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS6), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS5
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS5));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS5), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS4), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Com_Roc_01AS
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Com_Roc_01AS), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroPostProcessComponent? LUTPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LUTPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LUTPostProcess), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Stars
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Stars));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Stars), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Skybox
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skybox));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skybox), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPostProcessComponent? GlobalPostProcessVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalPostProcessVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalPostProcessVolume), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float CharacterLightHorizontal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterLightHorizontal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterLightHorizontal) = value;
		}
	}

	public unsafe float CurrTimeOfDay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrTimeOfDay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrTimeOfDay) = value;
		}
	}

	public unsafe bool EnableTODCycle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTODCycle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTODCycle) = value;
		}
	}

	public unsafe bool PauseTOD
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PauseTOD);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PauseTOD) = value;
		}
	}

	public unsafe bool 编辑器下更新
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_编辑器下更新);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_编辑器下更新) = value;
		}
	}

	public unsafe float TODCycleTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TODCycleTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TODCycleTime) = value;
		}
	}

	public unsafe FRotator SenenDirLightRot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenenDirLightRot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenenDirLightRot), value);
		}
	}

	public unsafe float MainLightAngleLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightAngleLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightAngleLimit) = value;
		}
	}

	public unsafe bool IsGIEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsGIEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsGIEnable) = value;
		}
	}

	public unsafe bool 使用随机的昼夜循环天气组
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用随机的昼夜循环天气组);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用随机的昼夜循环天气组) = value;
		}
	}

	public unsafe int 当前的天气组索引值
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前的天气组索引值);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前的天气组索引值) = value;
		}
	}

	public unsafe FLinearColor 太阳颜色
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_太阳颜色));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_太阳颜色), value);
		}
	}

	public TArray<FVector2D> SunLightExistTime
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SunLightExistTime ?? (_SunLightExistTime = new TArray<FVector2D>(((UnrealObject)this).NativePtr + __PropertyOffset_SunLightExistTime, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector2D>(SunLightExistTime, value);
		}
	}

	public TArray<FVector2D> MoonLightExistTime
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MoonLightExistTime ?? (_MoonLightExistTime = new TArray<FVector2D>(((UnrealObject)this).NativePtr + __PropertyOffset_MoonLightExistTime, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector2D>(MoonLightExistTime, value);
		}
	}

	public unsafe bool 运行时自动开始循环
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_运行时自动开始循环);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_运行时自动开始循环) = value;
		}
	}

	public unsafe bool UISceneRendering
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRendering);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRendering) = value;
		}
	}

	public unsafe bool IsRootGI
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRootGI);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRootGI) = value;
		}
	}

	public unsafe bool DEBUG_使用角色预览方向光
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_使用角色预览方向光);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_使用角色预览方向光) = value;
		}
	}

	public unsafe float DEBUG_角色预览方向光方向
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_角色预览方向光方向);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_角色预览方向光方向) = value;
		}
	}

	public unsafe int TotalDaysElapsed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TotalDaysElapsed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TotalDaysElapsed) = value;
		}
	}

	public unsafe float MoonFade
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonFade);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonFade) = value;
		}
	}

	public unsafe FVector2D MoonVisibleTime
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonVisibleTime));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonVisibleTime), value);
		}
	}

	public unsafe bool 编辑器下关闭LensFlare
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_编辑器下关闭LensFlare);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_编辑器下关闭LensFlare) = value;
		}
	}

	public unsafe bool 关闭雾效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭雾效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭雾效) = value;
		}
	}

	public unsafe bool RuntimeTimeEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RuntimeTimeEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RuntimeTimeEnable) = value;
		}
	}

	public unsafe float MainLightTickSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightTickSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightTickSecond) = value;
		}
	}

	public unsafe float MainLightTickCounter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightTickCounter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainLightTickCounter) = value;
		}
	}

	public unsafe bool ForceUpdateMainLightDir
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceUpdateMainLightDir);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceUpdateMainLightDir) = value;
		}
	}

	public unsafe float WindDir
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WindDir);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WindDir) = value;
		}
	}

	public unsafe bool 使用临时雾效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用临时雾效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用临时雾效) = value;
		}
	}

	public unsafe UMaterialInstance? TempFogMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TempFogMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TempFogMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? TempFogDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TempFogDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TempFogDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? SkyboxMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyboxMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyboxMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor SunDiscColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunDiscColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunDiscColor), value);
		}
	}

	public unsafe FLinearColor SunScatterColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunScatterColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunScatterColor), value);
		}
	}

	public unsafe float SunSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunSize) = value;
		}
	}

	public unsafe FLinearColor MoonDiscColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonDiscColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonDiscColor), value);
		}
	}

	public unsafe FLinearColor MoonScatterColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonScatterColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonScatterColor), value);
		}
	}

	public unsafe float MoonSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoonSize) = value;
		}
	}

	public unsafe FLinearColor HorizonColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizonColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizonColor), value);
		}
	}

	public unsafe float HorizonFalloff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizonFalloff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizonFalloff) = value;
		}
	}

	public unsafe FLinearColor ZenithColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZenithColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZenithColor), value);
		}
	}

	public unsafe float ExtremWeatherWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtremWeatherWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtremWeatherWeight) = value;
		}
	}

	public unsafe FLinearColor ST_TopColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_TopColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_TopColor), value);
		}
	}

	public unsafe FLinearColor ST_DomeColorTint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_DomeColorTint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_DomeColorTint), value);
		}
	}

	public unsafe float ST_TopWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_TopWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ST_TopWidth) = value;
		}
	}

	public unsafe UCurveFloat? CharMainLightCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMainLightCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMainLightCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? CharSkyLightCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharSkyLightCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharSkyLightCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool UseCharCustomLighting
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCharCustomLighting);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCharCustomLighting) = value;
		}
	}

	public unsafe FLinearColor CharAmbientColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharAmbientColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharAmbientColor), value);
		}
	}

	public unsafe FLinearColor CharSkinAmbientColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharSkinAmbientColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharSkinAmbientColor), value);
		}
	}

	public unsafe UCurveFloat? CharShadowCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharShadowCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharShadowCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? LightFunctionMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float LightFunctionIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionIntensity) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? LightFunctionDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool DEBUG开启无音区特殊地表
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG开启无音区特殊地表);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG开启无音区特殊地表) = value;
		}
	}

	public unsafe UMaterialInstance? LensFlareMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LensFlareMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LensFlareMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? LensFlareDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LensFlareDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LensFlareDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? MobileLensFlareMI_Ghost
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareMI_Ghost));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareMI_Ghost), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor Nadir_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Nadir_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Nadir_Color), value);
		}
	}

	public unsafe float Nadir_Falloff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Nadir_Falloff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Nadir_Falloff) = value;
		}
	}

	public unsafe float Sun_Scatter_Size
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sun_Scatter_Size);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sun_Scatter_Size) = value;
		}
	}

	public unsafe float Moon_Scatter_Size
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Moon_Scatter_Size);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Moon_Scatter_Size) = value;
		}
	}

	public unsafe UMaterialInstance? StarsMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StarsMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StarsMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float MainDirectionLightUpdateThreshold_Mobile
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDirectionLightUpdateThreshold_Mobile);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDirectionLightUpdateThreshold_Mobile) = value;
		}
	}

	public unsafe float MainDirectionLightUpdateThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDirectionLightUpdateThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDirectionLightUpdateThreshold) = value;
		}
	}

	public unsafe FVector GlobalWindDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalWindDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalWindDirection), value);
		}
	}

	public unsafe FVector GlobalWindRightDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalWindRightDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalWindRightDirection), value);
		}
	}

	public unsafe float DEBUG无音区特殊地表强度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG无音区特殊地表强度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG无音区特殊地表强度) = value;
		}
	}

	public unsafe float RealTimeOfDay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RealTimeOfDay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RealTimeOfDay) = value;
		}
	}

	public unsafe BP_Clouds_C? DynamicCloudsActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_Clouds_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicCloudsActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicCloudsActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float RainDensityChangeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainDensityChangeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainDensityChangeSpeed) = value;
		}
	}

	public unsafe float RainDensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainDensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainDensity) = value;
		}
	}

	public unsafe float SnowDensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnowDensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SnowDensity) = value;
		}
	}

	public unsafe float RainGravity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainGravity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainGravity) = value;
		}
	}

	public unsafe float RainGravityChangeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainGravityChangeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainGravityChangeSpeed) = value;
		}
	}

	public unsafe float RainWindPower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainWindPower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainWindPower) = value;
		}
	}

	public unsafe float RainWindPowerChangeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainWindPowerChangeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RainWindPowerChangeSpeed) = value;
		}
	}

	public unsafe bool CanSpawnEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanSpawnEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanSpawnEffect) = value;
		}
	}

	public unsafe float FinalSnowDensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalSnowDensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalSnowDensity) = value;
		}
	}

	public unsafe float FinalRainDensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRainDensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRainDensity) = value;
		}
	}

	public unsafe float FinalRainGravity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRainGravity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRainGravity) = value;
		}
	}

	public unsafe float DefaultSkyLightShadowSupplement
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSkyLightShadowSupplement);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSkyLightShadowSupplement) = value;
		}
	}

	public unsafe float DefaultSkyLightReflectionAddIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSkyLightReflectionAddIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSkyLightReflectionAddIntensity) = value;
		}
	}

	public unsafe UMaterialInstance? MobileLensFlareMI_Halo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareMI_Halo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareMI_Halo), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MobileLensFlareDMI_Ghost
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareDMI_Ghost));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareDMI_Ghost), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MobileLensFlareDMI_Halo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareDMI_Halo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileLensFlareDMI_Halo), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTexture2D? HeightMapTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightMapTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightMapTexture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool HeightMapUpdated
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightMapUpdated);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightMapUpdated) = value;
		}
	}

	public unsafe FVector SunLightDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunLightDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SunLightDirection), value);
		}
	}

	public unsafe bool IsComponentsEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsComponentsEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsComponentsEnable) = value;
		}
	}

	public unsafe UTexture? Last_LightFunction_Map
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Last_LightFunction_Map));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Last_LightFunction_Map), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTexture? InitLightFunctionMap
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InitLightFunctionMap));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InitLightFunctionMap), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float TODLightLoadingWait
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TODLightLoadingWait);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TODLightLoadingWait) = value;
		}
	}

	public unsafe float DayLightLoadingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DayLightLoadingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DayLightLoadingTime) = value;
		}
	}

	public unsafe float NightLightLoadingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NightLightLoadingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NightLightLoadingTime) = value;
		}
	}

	public unsafe int ComputeLightGridSkipFrames
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComputeLightGridSkipFrames);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComputeLightGridSkipFrames) = value;
		}
	}

	public unsafe UMaterialInstance? MilkyWayMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MilkyWayMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MilkyWayMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 使用主角位置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用主角位置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用主角位置) = value;
		}
	}

	public unsafe float DEBUG_角色预览方向光垂直方向
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_角色预览方向光垂直方向);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DEBUG_角色预览方向光垂直方向) = value;
		}
	}

	public FKuroCurveFloat FogTImeControl
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _FogTImeControl;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_FogTImeControl, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_FogTImeControl = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FogTImeControl, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool Is_Editor_Update
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Editor_Update);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Editor_Update) = value;
		}
	}

	public unsafe bool EnableImposterUpdate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableImposterUpdate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableImposterUpdate) = value;
		}
	}

	public unsafe float Clouds_Change_CD
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_CD);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_CD) = value;
		}
	}

	public unsafe float Clouds_Change_Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_Time) = value;
		}
	}

	public unsafe float Clouds_Change_Time_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_Time_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clouds_Change_Time_0) = value;
		}
	}

	public unsafe bool 启用时间参数写入
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用时间参数写入);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用时间参数写入) = value;
		}
	}

	public unsafe bool UINeedLerpData
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UINeedLerpData);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UINeedLerpData) = value;
		}
	}

	public unsafe bool bEnableLumen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableLumen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableLumen) = value;
		}
	}

	public unsafe UMaterialInstance? LightFunctionMaterial_seq
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionMaterial_seq));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFunctionMaterial_seq), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool Override_Cloud_Rotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Override_Cloud_Rotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Override_Cloud_Rotation) = value;
		}
	}

	public unsafe float Sequence_Cloud_Time_Control
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence_Cloud_Time_Control);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence_Cloud_Time_Control) = value;
		}
	}

	public unsafe float Sequence_Cloud_Time_Offset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence_Cloud_Time_Offset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence_Cloud_Time_Offset) = value;
		}
	}

	public unsafe UMaterialInstance? VolumetricLightFunctionMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumetricLightFunctionMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumetricLightFunctionMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool PerformanceLightExist
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLightExist);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLightExist) = value;
		}
	}

	public unsafe bool bEnableAutoExposure
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableAutoExposure);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableAutoExposure) = value;
		}
	}

	public unsafe bool PerformanceLightExist_MP4
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLightExist_MP4);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLightExist_MP4) = value;
		}
	}

	public unsafe bool BPScreenFilter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BPScreenFilter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BPScreenFilter) = value;
		}
	}

	public unsafe UMaterialInstance? Star_Material_V2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Star_Material_V2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Star_Material_V2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bCurrentPC
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCurrentPC);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCurrentPC) = value;
		}
	}

	public unsafe bool bSetDailyRandom
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetDailyRandom);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetDailyRandom) = value;
		}
	}

	public unsafe UMaterialInstance? FrozenMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FrozenMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FrozenMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? FrozenDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FrozenDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FrozenDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float TimeTotal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeTotal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeTotal) = value;
		}
	}

	public unsafe bool ChangeFrozen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeFrozen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeFrozen) = value;
		}
	}

	public unsafe bool Ini
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ini);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ini) = value;
		}
	}

	public unsafe bool NeedDissolve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedDissolve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedDissolve) = value;
		}
	}

	public unsafe float Change_Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Change_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Change_Speed) = value;
		}
	}

	public unsafe bool CloudControlDoOnce
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudControlDoOnce);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudControlDoOnce) = value;
		}
	}

	public TArray<string> CommandToolStartArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommandToolStartArray ?? (_CommandToolStartArray = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CommandToolStartArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CommandToolStartArray, value);
		}
	}

	public TArray<string> CommandToolEndArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommandToolEndArray ?? (_CommandToolEndArray = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CommandToolEndArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CommandToolEndArray, value);
		}
	}

	public TArray<float> CommandToolOriginalValueArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommandToolOriginalValueArray ?? (_CommandToolOriginalValueArray = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_CommandToolOriginalValueArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(CommandToolOriginalValueArray, value);
		}
	}

	public unsafe bool NeedResetActor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedResetActor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedResetActor) = value;
		}
	}

	public unsafe bool NeedRunEndCommand
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedRunEndCommand);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedRunEndCommand) = value;
		}
	}

	public unsafe float CloudsCD
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudsCD);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudsCD) = value;
		}
	}

	public unsafe int UpdateSkylightBlendNum
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateSkylightBlendNum);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateSkylightBlendNum) = value;
		}
	}

	public unsafe bool EnableSetSkyBlendingSkipCVar
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSetSkyBlendingSkipCVar);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSetSkyBlendingSkipCVar) = value;
		}
	}

	public unsafe bool DoOnceSetSkyBlendingSkipCVar
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoOnceSetSkyBlendingSkipCVar);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoOnceSetSkyBlendingSkipCVar) = value;
		}
	}

	public unsafe bool bEnableUpdateTimeTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableUpdateTimeTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableUpdateTimeTick) = value;
		}
	}

	public unsafe UMaterialInterface? FilmLookMaterialReference
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FilmLookMaterialReference));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FilmLookMaterialReference), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UTexture2D> FilmLookLUTReferences
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FilmLookLUTReferences ?? (_FilmLookLUTReferences = new TArray<UTexture2D>(((UnrealObject)this).NativePtr + __PropertyOffset_FilmLookLUTReferences, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UTexture2D>(FilmLookLUTReferences, value);
		}
	}

	public TSoftClassPtr<AActor> PopUpDecalsClass
	{
		get
		{
			return new TSoftClassPtr<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_PopUpDecalsClass, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PopUpDecalsClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public OnUISceneActiveChanged OnUISceneActiveChanged
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnUISceneActiveChanged ?? (_OnUISceneActiveChanged = new OnUISceneActiveChanged(((UnrealObject)this).NativePtr + __PropertyOffset_OnUISceneActiveChanged, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnUISceneActiveChanged, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe bool bUISceneActive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUISceneActive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUISceneActive) = value;
		}
	}

	public unsafe bool bMeshBlendSuppressedByQuality
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bMeshBlendSuppressedByQuality);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bMeshBlendSuppressedByQuality) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/GI/BP_GlobalGI.BP_GlobalGI_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GlobalGI_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GlobalGI_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateEclipse()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateEclipse_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateTimeOnce(float OverrideTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateTimeOnce_FunctionParams* ptr = (__UpdateTimeOnce_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateTimeOnce_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverrideTime = OverrideTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateTimeOnce_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UodateSkylightBlendTick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UodateSkylightBlendTick_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateVolumeCloudGodRay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateVolumeCloudGodRay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnGlobalGITick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnGlobalGITick_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateMeshBlend()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateMeshBlend_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ToggleShowDynamicSkyPlatform()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ToggleShowDynamicSkyPlatform_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpadteVolumertricCloud()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpadteVolumertricCloud_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCharacterRootPos()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCharacterRootPos_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_GIControlParamToGlobalShaderParam()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_GIControlParamToGlobalShaderParam_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateOriginSkyAtmosphere()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateOriginSkyAtmosphere_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateVolumeCloudLightWeight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateVolumeCloudLightWeight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IsPerformanceLightExist()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsPerformanceLightExist_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateOcean()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateOcean_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFrozen()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFrozen_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateEditor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateEditor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateBigWorld()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateBigWorld_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetMilkyWayDMI(ref UMaterialInstanceDynamic? DMIRet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetMilkyWayDMI_FunctionParams* ptr = (__GetMilkyWayDMI_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMilkyWayDMI_NativeFunctionPtr), (void*)ptr, 1);
		UMaterialInstanceDynamic? obj = DMIRet;
		ptr->DMIRet = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetMilkyWayDMI_NativeFunctionPtr, (void*)ptr);
		DMIRet = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(ptr->DMIRet);
	}

	[SkipLocalsInit]
	public unsafe virtual void updateLightFunctions()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __updateLightFunctions_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetParallaxCorrectCachedCrossFadeShadowDirection(ref FRotator NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetParallaxCorrectCachedCrossFadeShadowDirection_FunctionParams* ptr = (__GetParallaxCorrectCachedCrossFadeShadowDirection_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetParallaxCorrectCachedCrossFadeShadowDirection_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetParallaxCorrectCachedCrossFadeShadowDirection_NativeFunctionPtr, (void*)ptr);
		NewParam = ptr->NewParam;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetTODCharacterLighting(FLinearColor mainLight, float mainLightIntensity, FLinearColor skyLight, float skyLightIntensity, ref FLinearColor FrontSideLight, ref FLinearColor BackSideLight)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__GetTODCharacterLighting_FunctionParams* ptr = (__GetTODCharacterLighting_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetTODCharacterLighting_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->mainLight, mainLight);
		ptr->mainLightIntensity = mainLightIntensity;
		Unsafe.Write(&ptr->skyLight, skyLight);
		ptr->skyLightIntensity = skyLightIntensity;
		Unsafe.Write(&ptr->FrontSideLight, FrontSideLight);
		Unsafe.Write(&ptr->BackSideLight, BackSideLight);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetTODCharacterLighting_NativeFunctionPtr, (void*)ptr);
		FrontSideLight = ptr->FrontSideLight;
		BackSideLight = ptr->BackSideLight;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetParallaxCorrectCachedShadowDirection(ref FRotator NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetParallaxCorrectCachedShadowDirection_FunctionParams* ptr = (__GetParallaxCorrectCachedShadowDirection_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetParallaxCorrectCachedShadowDirection_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetParallaxCorrectCachedShadowDirection_NativeFunctionPtr, (void*)ptr);
		NewParam = ptr->NewParam;
	}

	[SkipLocalsInit]
	public unsafe virtual FLinearColor Clamp_Luminance(FLinearColor InColor, float Min, float Max)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		__Clamp_Luminance_FunctionParams* ptr = (__Clamp_Luminance_FunctionParams*)(((long)stackalloc byte[123] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Clamp_Luminance_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InColor, InColor);
		ptr->Min = Min;
		ptr->Max = Max;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Clamp_Luminance_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual FVector EulerToForward(float Pitch, float Yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__EulerToForward_FunctionParams* ptr = (__EulerToForward_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EulerToForward_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Pitch = Pitch;
		ptr->Yaw = Yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EulerToForward_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Dynamic_Clouds()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Dynamic_Clouds_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetStarsDMI(ref UMaterialInstanceDynamic? DMIRet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetStarsDMI_FunctionParams* ptr = (__GetStarsDMI_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetStarsDMI_NativeFunctionPtr), (void*)ptr, 1);
		UMaterialInstanceDynamic? obj = DMIRet;
		ptr->DMIRet = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetStarsDMI_NativeFunctionPtr, (void*)ptr);
		DMIRet = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(ptr->DMIRet);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateClusteredStuff()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateClusteredStuff_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSkyboxDMI(ref UMaterialInstanceDynamic? DMIRet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSkyboxDMI_FunctionParams* ptr = (__GetSkyboxDMI_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSkyboxDMI_NativeFunctionPtr), (void*)ptr, 1);
		UMaterialInstanceDynamic? obj = DMIRet;
		ptr->DMIRet = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSkyboxDMI_NativeFunctionPtr, (void*)ptr);
		DMIRet = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(ptr->DMIRet);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSkybox()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSkybox_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Misc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Misc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFlowmapSkybox()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFlowmapSkybox_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 申时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __申时_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 下午()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下午_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 上午()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __上午_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 辰时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __辰时_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Day_Night_Data_Layer()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Day_Night_Data_Layer_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 夜晚到清晨()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __夜晚到清晨_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 黄昏到夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __黄昏到夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 黄昏()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __黄昏_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 中午()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __中午_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 清晨()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __清晨_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSkyDome()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSkyDome_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitGI()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitGI_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_All_Components_States(bool IsEnable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Set_All_Components_States_FunctionParams* ptr = (__Set_All_Components_States_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_All_Components_States_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEnable = IsEnable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_All_Components_States_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLightShaft()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLightShaft_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetLightDirectionFromVH(float Vertical, float Horizontal, ref FRotator Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetLightDirectionFromVH_FunctionParams* ptr = (__GetLightDirectionFromVH_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetLightDirectionFromVH_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Vertical = Vertical;
		ptr->Horizontal = Horizontal;
		Unsafe.Write(&ptr->Result, Result);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetLightDirectionFromVH_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePostProcessVolume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePostProcessVolume_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLightParameters()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLightParameters_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Light_Direction()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Light_Direction_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Main_Light()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Main_Light_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_UI_Env()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_UI_Env_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateTime()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateTime_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetViewLocation(ref FVector WorldPosition, ref bool Suc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		__GetViewLocation_FunctionParams* ptr = (__GetViewLocation_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetViewLocation_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->WorldPosition, WorldPosition);
		ptr->Suc = Suc;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetViewLocation_NativeFunctionPtr, (void*)ptr);
		WorldPosition = ptr->WorldPosition;
		Suc = ptr->Suc;
	}

	[SkipLocalsInit]
	public unsafe virtual void InitFeature()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitFeature_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CalculateLightDirectionWithLimit(float V, float H, float Time, ref FRotator NewParam)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__CalculateLightDirectionWithLimit_FunctionParams* ptr = (__CalculateLightDirectionWithLimit_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalculateLightDirectionWithLimit_NativeFunctionPtr), (void*)ptr, 1);
		ptr->V = V;
		ptr->H = H;
		ptr->Time = Time;
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalculateLightDirectionWithLimit_NativeFunctionPtr, (void*)ptr);
		NewParam = ptr->NewParam;
	}

	[SkipLocalsInit]
	public unsafe virtual void CalculateLightDirection(float Vertical, float Horizontal, float Time, ref FRotator NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		__CalculateLightDirection_FunctionParams* ptr = (__CalculateLightDirection_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalculateLightDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Vertical = Vertical;
		ptr->Horizontal = Horizontal;
		ptr->Time = Time;
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalculateLightDirection_NativeFunctionPtr, (void*)ptr);
		NewParam = ptr->NewParam;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateAtmosphere()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateAtmosphere_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSkyLight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSkyLight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Get_Scene_Light_Direction(ref FVector LightDir)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__Get_Scene_Light_Direction_FunctionParams* ptr = (__Get_Scene_Light_Direction_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Get_Scene_Light_Direction_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->LightDir, LightDir);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Get_Scene_Light_Direction_NativeFunctionPtr, (void*)ptr);
		LightDir = ptr->LightDir;
	}

	[SkipLocalsInit]
	public unsafe virtual void InitGICompoemnt()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitGICompoemnt_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitMaterials()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitMaterials_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateWind()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateWind_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Get2SkyboxLerpWeight(float startSetting, float EndSetting, float CurrentTime, ref float Weight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Get2SkyboxLerpWeight_FunctionParams* ptr = (__Get2SkyboxLerpWeight_FunctionParams*)(((long)stackalloc byte[67] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Get2SkyboxLerpWeight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->startSetting = startSetting;
		ptr->EndSetting = EndSetting;
		ptr->CurrentTime = CurrentTime;
		ptr->Weight = Weight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Get2SkyboxLerpWeight_NativeFunctionPtr, (void*)ptr);
		Weight = ptr->Weight;
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Env()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Env_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFog()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFog_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateGIData(bool Skip_Lerp_Data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateGIData_FunctionParams* ptr = (__UpdateGIData_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateGIData_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Skip_Lerp_Data = Skip_Lerp_Data;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateGIData_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCharacterGI()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCharacterGI_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GI_UpdateSceneUI(bool Active)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GI_UpdateSceneUI_FunctionParams* ptr = (__GI_UpdateSceneUI_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GI_UpdateSceneUI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Active = Active;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GI_UpdateSceneUI_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroTickEditor(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroTickEditor_FunctionParams* ptr = (__OnKuroTickEditor_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroTickEditor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroTickEditor_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroTickEditor_Implementation(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroTickEditor_FunctionParams* ptr = (__OnKuroTickEditor_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroTickEditor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroTickEditor_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroTick(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroTick_FunctionParams* ptr = (__OnKuroTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroTick_Implementation(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroTick_FunctionParams* ptr = (__OnKuroTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroInit_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroRuntimeDestroy()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroRuntimeDestroy_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroRuntimeDestroy_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroRuntimeDestroy_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroSetRuntimeTime(float CurrentTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroSetRuntimeTime_FunctionParams* ptr = (__OnKuroSetRuntimeTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroSetRuntimeTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CurrentTime = CurrentTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroSetRuntimeTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroSetRuntimeTime_Implementation(float CurrentTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroSetRuntimeTime_FunctionParams* ptr = (__OnKuroSetRuntimeTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroSetRuntimeTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CurrentTime = CurrentTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroSetRuntimeTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroStartUiScene(string InName, ULevel? InUILevel)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroStartUiScene_FunctionParams* ptr = (__OnKuroStartUiScene_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroStartUiScene_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->InName), InName);
		ptr->InUILevel = ((InUILevel != null) ? ((UnrealObject)InUILevel).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroStartUiScene_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroStartUiScene_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroStartUiScene_Implementation(string InName, ULevel? InUILevel)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__OnKuroStartUiScene_FunctionParams* ptr = (__OnKuroStartUiScene_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroStartUiScene_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->InName), InName);
		ptr->InUILevel = ((InUILevel != null) ? ((UnrealObject)InUILevel).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroStartUiScene_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnKuroStartUiScene_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void OnKuroEndUiScene()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnKuroEndUiScene_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnKuroEndUiScene_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnKuroEndUiScene_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_GlobalGI_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
