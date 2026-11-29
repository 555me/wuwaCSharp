#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameUserSettings")]
[UnrealStructLayout(472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 472)]
public class UGameUserSettings : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.GameUserSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseVSync;

	internal static int __PropertyOffset_bUseDynamicResolution;

	internal static int __PropertyOffset_ResolutionSizeX;

	internal static int __PropertyOffset_ResolutionSizeY;

	internal static int __PropertyOffset_LastUserConfirmedResolutionSizeX;

	internal static int __PropertyOffset_LastUserConfirmedResolutionSizeY;

	internal static int __PropertyOffset_WindowPosX;

	internal static int __PropertyOffset_WindowPosY;

	internal static int __PropertyOffset_FullscreenMode;

	internal static int __PropertyOffset_GameQualitySettingLevel;

	internal static int __PropertyOffset_LastConfirmedFullscreenMode;

	internal static int __PropertyOffset_PreferredFullscreenMode;

	internal static int __PropertyOffset_Version;

	internal static int __PropertyOffset_AudioQualityLevel;

	internal static int __PropertyOffset_LastConfirmedAudioQualityLevel;

	internal static int __PropertyOffset_FrameRateLimit;

	internal static int __PropertyOffset_FramePace;

	internal static int __PropertyOffset_DesiredScreenWidth;

	internal static int __PropertyOffset_bUseDesiredScreenHeight;

	internal static int __PropertyOffset_DesiredScreenHeight;

	internal static int __PropertyOffset_LastUserConfirmedDesiredScreenWidth;

	internal static int __PropertyOffset_LastUserConfirmedDesiredScreenHeight;

	internal static int __PropertyOffset_LastRecommendedScreenWidth;

	internal static int __PropertyOffset_LastRecommendedScreenHeight;

	internal static int __PropertyOffset_LastCPUBenchmarkResult;

	internal static int __PropertyOffset_LastGPUBenchmarkResult;

	internal static int __PropertyOffset_LastCPUBenchmarkSteps;

	private TArray<float>? _LastCPUBenchmarkSteps;

	internal static int __PropertyOffset_LastGPUBenchmarkSteps;

	private TArray<float>? _LastGPUBenchmarkSteps;

	internal static int __PropertyOffset_LastGPUBenchmarkMultiplier;

	internal static int __PropertyOffset_bUseHDRDisplayOutput;

	internal static int __PropertyOffset_HDRDisplayOutputNits;

	internal static int __PropertyOffset_OnGameUserSettingsUINeedsUpdate;

	private FOnGameUserSettingsUINeedsUpdate? _OnGameUserSettingsUINeedsUpdate;

	public unsafe bool bUseVSync
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseVSync);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseVSync) = value;
		}
	}

	public unsafe bool bUseDynamicResolution
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDynamicResolution);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDynamicResolution) = value;
		}
	}

	public unsafe uint ResolutionSizeX
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_ResolutionSizeX);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_ResolutionSizeX) = value;
		}
	}

	public unsafe uint ResolutionSizeY
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_ResolutionSizeY);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_ResolutionSizeY) = value;
		}
	}

	public unsafe uint LastUserConfirmedResolutionSizeX
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_LastUserConfirmedResolutionSizeX);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_LastUserConfirmedResolutionSizeX) = value;
		}
	}

	public unsafe uint LastUserConfirmedResolutionSizeY
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_LastUserConfirmedResolutionSizeY);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_LastUserConfirmedResolutionSizeY) = value;
		}
	}

	public unsafe int WindowPosX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WindowPosX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WindowPosX) = value;
		}
	}

	public unsafe int WindowPosY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WindowPosY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WindowPosY) = value;
		}
	}

	public unsafe int FullscreenMode
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FullscreenMode);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FullscreenMode) = value;
		}
	}

	public unsafe int GameQualitySettingLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GameQualitySettingLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GameQualitySettingLevel) = value;
		}
	}

	public unsafe int LastConfirmedFullscreenMode
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastConfirmedFullscreenMode);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastConfirmedFullscreenMode) = value;
		}
	}

	public unsafe int PreferredFullscreenMode
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PreferredFullscreenMode);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PreferredFullscreenMode) = value;
		}
	}

	public unsafe uint Version
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_Version);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_Version) = value;
		}
	}

	public unsafe int AudioQualityLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AudioQualityLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AudioQualityLevel) = value;
		}
	}

	public unsafe int LastConfirmedAudioQualityLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastConfirmedAudioQualityLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastConfirmedAudioQualityLevel) = value;
		}
	}

	public unsafe float FrameRateLimit
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrameRateLimit);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrameRateLimit) = value;
		}
	}

	public unsafe int FramePace
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FramePace);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FramePace) = value;
		}
	}

	public unsafe int DesiredScreenWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DesiredScreenWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DesiredScreenWidth) = value;
		}
	}

	public unsafe bool bUseDesiredScreenHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDesiredScreenHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDesiredScreenHeight) = value;
		}
	}

	public unsafe int DesiredScreenHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DesiredScreenHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DesiredScreenHeight) = value;
		}
	}

	public unsafe int LastUserConfirmedDesiredScreenWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastUserConfirmedDesiredScreenWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastUserConfirmedDesiredScreenWidth) = value;
		}
	}

	public unsafe int LastUserConfirmedDesiredScreenHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastUserConfirmedDesiredScreenHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastUserConfirmedDesiredScreenHeight) = value;
		}
	}

	public unsafe float LastRecommendedScreenWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastRecommendedScreenWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastRecommendedScreenWidth) = value;
		}
	}

	public unsafe float LastRecommendedScreenHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastRecommendedScreenHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastRecommendedScreenHeight) = value;
		}
	}

	public unsafe float LastCPUBenchmarkResult
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastCPUBenchmarkResult);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastCPUBenchmarkResult) = value;
		}
	}

	public unsafe float LastGPUBenchmarkResult
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastGPUBenchmarkResult);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastGPUBenchmarkResult) = value;
		}
	}

	public TArray<float> LastCPUBenchmarkSteps
	{
		get
		{
			FastCheckIsValid();
			return _LastCPUBenchmarkSteps ?? (_LastCPUBenchmarkSteps = new TArray<float>(NativePtr + __PropertyOffset_LastCPUBenchmarkSteps, this));
		}
		set
		{
			LastCPUBenchmarkSteps.CopyAssign(value);
		}
	}

	public TArray<float> LastGPUBenchmarkSteps
	{
		get
		{
			FastCheckIsValid();
			return _LastGPUBenchmarkSteps ?? (_LastGPUBenchmarkSteps = new TArray<float>(NativePtr + __PropertyOffset_LastGPUBenchmarkSteps, this));
		}
		set
		{
			LastGPUBenchmarkSteps.CopyAssign(value);
		}
	}

	public unsafe float LastGPUBenchmarkMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastGPUBenchmarkMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastGPUBenchmarkMultiplier) = value;
		}
	}

	public unsafe bool bUseHDRDisplayOutput
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseHDRDisplayOutput);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseHDRDisplayOutput) = value;
		}
	}

	public unsafe int HDRDisplayOutputNits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HDRDisplayOutputNits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HDRDisplayOutputNits) = value;
		}
	}

	public FOnGameUserSettingsUINeedsUpdate OnGameUserSettingsUINeedsUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnGameUserSettingsUINeedsUpdate ?? (_OnGameUserSettingsUINeedsUpdate = new FOnGameUserSettingsUINeedsUpdate(NativePtr + __PropertyOffset_OnGameUserSettingsUINeedsUpdate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGameUserSettingsUINeedsUpdate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameUserSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameUserSettings(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ValidateSettings()
	{
		__ValidateSettings_Internal(NativePtr);
	}

	public bool SupportsHDRDisplayOutput()
	{
		return __SupportsHDRDisplayOutput_Internal(NativePtr);
	}

	public void SetVSyncEnabled(bool bEnable)
	{
		__SetVSyncEnabled_Internal(NativePtr, bEnable);
	}

	public void SetVisualEffectQuality(int Value)
	{
		__SetVisualEffectQuality_Internal(NativePtr, Value);
	}

	public void SetViewDistanceQuality(int Value)
	{
		__SetViewDistanceQuality_Internal(NativePtr, Value);
	}

	public void SetToDefaults()
	{
		__SetToDefaults_Internal(NativePtr);
	}

	public void SetTextureQuality(int Value)
	{
		__SetTextureQuality_Internal(NativePtr, Value);
	}

	public void SetShadowQuality(int Value)
	{
		__SetShadowQuality_Internal(NativePtr, Value);
	}

	public void SetShadingQuality(int Value)
	{
		__SetShadingQuality_Internal(NativePtr, Value);
	}

	public void SetScreenResolution(FIntPoint Resolution)
	{
		__SetScreenResolution_Internal(NativePtr, Resolution);
	}

	public void SetResolutionScaleValueEx(float NewScaleValue)
	{
		__SetResolutionScaleValueEx_Internal(NativePtr, NewScaleValue);
	}

	public void SetResolutionScaleValue(int NewScaleValue)
	{
		__SetResolutionScaleValue_Internal(NativePtr, NewScaleValue);
	}

	public void SetResolutionScaleNormalized(float NewScaleNormalized)
	{
		__SetResolutionScaleNormalized_Internal(NativePtr, NewScaleNormalized);
	}

	public void SetPostProcessingQuality(int Value)
	{
		__SetPostProcessingQuality_Internal(NativePtr, Value);
	}

	public void SetOverallScalabilityLevel(int Value)
	{
		__SetOverallScalabilityLevel_Internal(NativePtr, Value);
	}

	public void SetMobileGameQualitySettingLevel(float InGameQualitySettingLevel)
	{
		__SetMobileGameQualitySettingLevel_Internal(NativePtr, InGameQualitySettingLevel);
	}

	public void SetGameQualitySettingLevel(float InGameQualitySettingLevel)
	{
		__SetGameQualitySettingLevel_Internal(NativePtr, InGameQualitySettingLevel);
	}

	public void SetFullscreenMode(EWindowMode InFullscreenMode)
	{
		__SetFullscreenMode_Internal(NativePtr, InFullscreenMode);
	}

	public void SetFrameRateLimit(float NewLimit)
	{
		__SetFrameRateLimit_Internal(NativePtr, NewLimit);
	}

	public void SetFramePace(int NewPace)
	{
		__SetFramePace_Internal(NativePtr, NewPace);
	}

	public void SetFoliageQuality(int Value)
	{
		__SetFoliageQuality_Internal(NativePtr, Value);
	}

	public void SetDynamicResolutionEnabled(bool bEnable)
	{
		__SetDynamicResolutionEnabled_Internal(NativePtr, bEnable);
	}

	public void SetBenchmarkFallbackValues()
	{
		__SetBenchmarkFallbackValues_Internal(NativePtr);
	}

	public void SetAudioQualityLevel(int QualityLevel)
	{
		__SetAudioQualityLevel_Internal(NativePtr, QualityLevel);
	}

	public void SetAntiAliasingQuality(int Value)
	{
		__SetAntiAliasingQuality_Internal(NativePtr, Value);
	}

	public void SaveSettings()
	{
		__SaveSettings_Internal(NativePtr);
	}

	public void RunHardwareBenchmark(int WorkScale = 10, float CPUMultiplier = 1f, float GPUMultiplier = 1f)
	{
		__RunHardwareBenchmark_Internal(NativePtr, WorkScale, CPUMultiplier, GPUMultiplier);
	}

	public void RevertVideoMode()
	{
		__RevertVideoMode_Internal(NativePtr);
	}

	public void ResetToCurrentSettings()
	{
		__ResetToCurrentSettings_Internal(NativePtr);
	}

	public void LoadSettings(bool bForceReload = false)
	{
		__LoadSettings_Internal(NativePtr, bForceReload);
	}

	public bool IsVSyncEnabled()
	{
		return __IsVSyncEnabled_Internal(NativePtr);
	}

	public bool IsVSyncDirty()
	{
		return __IsVSyncDirty_Internal(NativePtr);
	}

	public bool IsScreenResolutionDirty()
	{
		return __IsScreenResolutionDirty_Internal(NativePtr);
	}

	public bool IsHDREnabled()
	{
		return __IsHDREnabled_Internal(NativePtr);
	}

	public bool IsFullscreenModeDirty()
	{
		return __IsFullscreenModeDirty_Internal(NativePtr);
	}

	public bool IsDynamicResolutionEnabled()
	{
		return __IsDynamicResolutionEnabled_Internal(NativePtr);
	}

	public bool IsDynamicResolutionDirty()
	{
		return __IsDynamicResolutionDirty_Internal(NativePtr);
	}

	public bool IsDirty()
	{
		return __IsDirty_Internal(NativePtr);
	}

	public int GetVisualEffectQuality()
	{
		return __GetVisualEffectQuality_Internal(NativePtr);
	}

	public int GetViewDistanceQuality()
	{
		return __GetViewDistanceQuality_Internal(NativePtr);
	}

	public int GetTextureQuality()
	{
		return __GetTextureQuality_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSyncInterval();

	public int GetShadowQuality()
	{
		return __GetShadowQuality_Internal(NativePtr);
	}

	public int GetShadingQuality()
	{
		return __GetShadingQuality_Internal(NativePtr);
	}

	public FIntPoint GetScreenResolution()
	{
		return __GetScreenResolution_Internal(NativePtr);
	}

	public float GetResolutionScaleNormalized()
	{
		return __GetResolutionScaleNormalized_Internal(NativePtr);
	}

	public unsafe void GetResolutionScaleInformationEx(ref float CurrentScaleNormalized, ref float CurrentScaleValue, ref float MinScaleValue, ref float MaxScaleValue)
	{
		fixed (float* ptr = &CurrentScaleNormalized)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &CurrentScaleValue)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &MinScaleValue)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &MaxScaleValue)
					{
						void* ptr8 = ptr7;
						__GetResolutionScaleInformationEx_Internal(NativePtr, ref CurrentScaleNormalized, ref CurrentScaleValue, ref MinScaleValue, ref MaxScaleValue);
					}
				}
			}
		}
	}

	public unsafe void GetResolutionScaleInformation(ref float CurrentScaleNormalized, ref int CurrentScaleValue, ref int MinScaleValue, ref int MaxScaleValue)
	{
		fixed (float* ptr = &CurrentScaleNormalized)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &CurrentScaleValue)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &MinScaleValue)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &MaxScaleValue)
					{
						void* ptr8 = ptr7;
						__GetResolutionScaleInformation_Internal(NativePtr, ref CurrentScaleNormalized, ref CurrentScaleValue, ref MinScaleValue, ref MaxScaleValue);
					}
				}
			}
		}
	}

	public float GetRecommendedResolutionScale()
	{
		return __GetRecommendedResolutionScale_Internal(NativePtr);
	}

	public TEnumAsByte<EWindowMode> GetPreferredFullscreenMode()
	{
		return __GetPreferredFullscreenMode_Internal(NativePtr);
	}

	public int GetPostProcessingQuality()
	{
		return __GetPostProcessingQuality_Internal(NativePtr);
	}

	public int GetOverallScalabilityLevel()
	{
		return __GetOverallScalabilityLevel_Internal(NativePtr);
	}

	public int GetMobileGameQualitySettingLevel()
	{
		return __GetMobileGameQualitySettingLevel_Internal(NativePtr);
	}

	public FIntPoint GetLastConfirmedScreenResolution()
	{
		return __GetLastConfirmedScreenResolution_Internal(NativePtr);
	}

	public TEnumAsByte<EWindowMode> GetLastConfirmedFullscreenMode()
	{
		return __GetLastConfirmedFullscreenMode_Internal(NativePtr);
	}

	public static UGameUserSettings? GetGameUserSettings()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameUserSettings>(__GetGameUserSettings_Internal());
	}

	public int GetGameQualitySettingLevel()
	{
		return __GetGameQualitySettingLevel_Internal(NativePtr);
	}

	public TEnumAsByte<EWindowMode> GetFullscreenMode()
	{
		return __GetFullscreenMode_Internal(NativePtr);
	}

	public float GetFrameRateLimit()
	{
		return __GetFrameRateLimit_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetFramePace();

	public int GetFoliageQuality()
	{
		return __GetFoliageQuality_Internal(NativePtr);
	}

	public FIntPoint GetDesktopResolution()
	{
		return __GetDesktopResolution_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint GetDefaultWindowPosition();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern TEnumAsByte<EWindowMode> GetDefaultWindowMode();

	public float GetDefaultResolutionScale()
	{
		return __GetDefaultResolutionScale_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint GetDefaultResolution();

	public int GetCurrentHDRDisplayNits()
	{
		return __GetCurrentHDRDisplayNits_Internal(NativePtr);
	}

	public int GetAudioQualityLevel()
	{
		return __GetAudioQualityLevel_Internal(NativePtr);
	}

	public int GetAntiAliasingQuality()
	{
		return __GetAntiAliasingQuality_Internal(NativePtr);
	}

	public void EnableHDRDisplayOutput(bool bEnable, int DisplayNits = 1000)
	{
		__EnableHDRDisplayOutput_Internal(NativePtr, bEnable, DisplayNits);
	}

	public void ConfirmVideoMode()
	{
		__ConfirmVideoMode_Internal(NativePtr);
	}

	public void ApplySettings(bool bCheckForCommandLineOverrides)
	{
		__ApplySettings_Internal(NativePtr, bCheckForCommandLineOverrides);
	}

	public void ApplyResolutionSettings(bool bCheckForCommandLineOverrides)
	{
		__ApplyResolutionSettings_Internal(NativePtr, bCheckForCommandLineOverrides);
	}

	public void ApplyNonResolutionSettings()
	{
		__ApplyNonResolutionSettings_Internal(NativePtr);
	}

	public void ApplyHardwareBenchmarkResults()
	{
		__ApplyHardwareBenchmarkResults_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ValidateSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SupportsHDRDisplayOutput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVSyncEnabled_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVisualEffectQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetViewDistanceQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToDefaults_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextureQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadingQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScreenResolution_Internal(nint @this, FIntPoint Resolution);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetResolutionScaleValueEx_Internal(nint @this, float NewScaleValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetResolutionScaleValue_Internal(nint @this, int NewScaleValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetResolutionScaleNormalized_Internal(nint @this, float NewScaleNormalized);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPostProcessingQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOverallScalabilityLevel_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMobileGameQualitySettingLevel_Internal(nint @this, float InGameQualitySettingLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameQualitySettingLevel_Internal(nint @this, float InGameQualitySettingLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFullscreenMode_Internal(nint @this, TEnumAsByte<EWindowMode> InFullscreenMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFrameRateLimit_Internal(nint @this, float NewLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFramePace_Internal(nint @this, int NewPace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFoliageQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDynamicResolutionEnabled_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBenchmarkFallbackValues_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAudioQualityLevel_Internal(nint @this, int QualityLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAntiAliasingQuality_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RunHardwareBenchmark_Internal(nint @this, int WorkScale, float CPUMultiplier, float GPUMultiplier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RevertVideoMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetToCurrentSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadSettings_Internal(nint @this, bool bForceReload);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsVSyncEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsVSyncDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsScreenResolutionDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsHDREnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFullscreenModeDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDynamicResolutionEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDynamicResolutionDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetVisualEffectQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetViewDistanceQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTextureQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetShadowQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetShadingQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint __GetScreenResolution_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetResolutionScaleNormalized_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetResolutionScaleInformationEx_Internal(nint @this, ref float CurrentScaleNormalized, ref float CurrentScaleValue, ref float MinScaleValue, ref float MaxScaleValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetResolutionScaleInformation_Internal(nint @this, ref float CurrentScaleNormalized, ref int CurrentScaleValue, ref int MinScaleValue, ref int MaxScaleValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRecommendedResolutionScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EWindowMode> __GetPreferredFullscreenMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPostProcessingQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOverallScalabilityLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMobileGameQualitySettingLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint __GetLastConfirmedScreenResolution_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EWindowMode> __GetLastConfirmedFullscreenMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameUserSettings_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGameQualitySettingLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EWindowMode> __GetFullscreenMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFrameRateLimit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFoliageQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint __GetDesktopResolution_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDefaultResolutionScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCurrentHDRDisplayNits_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAudioQualityLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAntiAliasingQuality_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableHDRDisplayOutput_Internal(nint @this, bool bEnable, int DisplayNits);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConfirmVideoMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySettings_Internal(nint @this, bool bCheckForCommandLineOverrides);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyResolutionSettings_Internal(nint @this, bool bCheckForCommandLineOverrides);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyNonResolutionSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyHardwareBenchmarkResults_Internal(nint @this);

	static UGameUserSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameUserSettings");
	}

	protected UGameUserSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
