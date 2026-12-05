#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroGISystem")]
[UnrealStructLayout(1504, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1504)]
public class UKuroGISystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroGISystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WeatherData;

	private TMap<FName, UObject>? _WeatherData;

	public TMap<FName, UObject> WeatherData
	{
		get
		{
			FastCheckIsValid();
			return _WeatherData ?? (_WeatherData = new TMap<FName, UObject>(NativePtr + __PropertyOffset_WeatherData, this));
		}
		set
		{
			WeatherData.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGISystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGISystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool Start3DUISceneRendering(string InLevelName)
	{
		FString InLevelName2 = FString.AllocTemp(InLevelName);
		bool result = __Start3DUISceneRendering_Internal(NativePtr, in InLevelName2);
		FString.NativeDestruct(&InLevelName2);
		return result;
	}

	public static void SetKuroSeqPost(UWorld? InWorld, UKuroSeqPostParameter? SeqPostDA)
	{
		__SetKuroSeqPost_Internal(InWorld?.NativePtr ?? IntPtr.Zero, SeqPostDA?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetKuroScreenFilterInterpolation(UWorld? InWorld, int ScreenFilterIndex, float X, float Y, float Intensity)
	{
		__SetKuroScreenFilterInterpolation_Internal(InWorld?.NativePtr ?? IntPtr.Zero, ScreenFilterIndex, X, Y, Intensity);
	}

	public static void SetKuroAdvancedModeScreenFilter(UWorld? InWorld, int ScreenFilterIndex, float X, float Y, float Intensity, float KuroSharpenIntensity, float AdModeBrightness, float AdModeScreenFilterContrast, float AdModeScreenFilteColorTemperature, float AdModeScreenFilterSaturation, float AdModeBloom, float AdModeNoiseIntensity, float AdModeShadowIntensity, float AdModeGamma, float AdModeHalation)
	{
		__SetKuroAdvancedModeScreenFilter_Internal(InWorld?.NativePtr ?? IntPtr.Zero, ScreenFilterIndex, X, Y, Intensity, KuroSharpenIntensity, AdModeBrightness, AdModeScreenFilterContrast, AdModeScreenFilteColorTemperature, AdModeScreenFilterSaturation, AdModeBloom, AdModeNoiseIntensity, AdModeShadowIntensity, AdModeGamma, AdModeHalation);
	}

	public bool IsUISceneRendering()
	{
		return __IsUISceneRendering_Internal(NativePtr);
	}

	public bool IsLastTickGIActor(AKuroGlobalGI? Actor)
	{
		return __IsLastTickGIActor_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public EKuroUI3DState GetUISceneRenderingState()
	{
		return __GetUISceneRenderingState_Internal(NativePtr);
	}

	public AKuroGlobalGI? GetKuroGlobalGIActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroGlobalGI>(__GetKuroGlobalGIActor_Internal(NativePtr));
	}

	public static UKuroGISystem? GetKuroGISystem(UWorld? InWorld)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroGISystem>(__GetKuroGISystem_Internal(InWorld?.NativePtr ?? IntPtr.Zero));
	}

	public bool End3DUISceneRendering()
	{
		return __End3DUISceneRendering_Internal(NativePtr);
	}

	public void DoTransition(FName CollectionName, int TransitionState, float TransitionTime)
	{
		__DoTransition_Internal(NativePtr, CollectionName, TransitionState, TransitionTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool CheckWindowsSupportHDR();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool CheckWindowsEnableHDR();

	public static void ApplyHDRMetaData(UWorld? InWorld, float UINit, float GlobalNit)
	{
		__ApplyHDRMetaData_Internal(InWorld?.NativePtr ?? IntPtr.Zero, UINit, GlobalNit);
	}

	public static void ApplyEyeProtectionTexture(UWorld? InWorld, float TextureIntensityID, float EnvironmentID)
	{
		__ApplyEyeProtectionTexture_Internal(InWorld?.NativePtr ?? IntPtr.Zero, TextureIntensityID, EnvironmentID);
	}

	public static void ApplyEyeProtectionTemperature(UWorld? InWorld, float Temperature, float EnvironmentID)
	{
		__ApplyEyeProtectionTemperature_Internal(InWorld?.NativePtr ?? IntPtr.Zero, Temperature, EnvironmentID);
	}

	public static void ApplyEyeProtectionStrength(UWorld? InWorld, float EyeProtectIntensity, float EnvironmentID)
	{
		__ApplyEyeProtectionStrength_Internal(InWorld?.NativePtr ?? IntPtr.Zero, EyeProtectIntensity, EnvironmentID);
	}

	public static void ApplyEyeProtectionEnvironment(UWorld? InWorld, float EnvironmentID)
	{
		__ApplyEyeProtectionEnvironment_Internal(InWorld?.NativePtr ?? IntPtr.Zero, EnvironmentID);
	}

	public static void ApplyEyeProtectionBrightness(UWorld? InWorld, float Brightness, float EnvironmentID)
	{
		__ApplyEyeProtectionBrightness_Internal(InWorld?.NativePtr ?? IntPtr.Zero, Brightness, EnvironmentID);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Start3DUISceneRendering_Internal(nint @this, in FString InLevelName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroSeqPost_Internal(nint InWorld, nint SeqPostDA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroScreenFilterInterpolation_Internal(nint InWorld, int ScreenFilterIndex, float X, float Y, float Intensity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroAdvancedModeScreenFilter_Internal(nint InWorld, int ScreenFilterIndex, float X, float Y, float Intensity, float KuroSharpenIntensity, float AdModeBrightness, float AdModeScreenFilterContrast, float AdModeScreenFilteColorTemperature, float AdModeScreenFilterSaturation, float AdModeBloom, float AdModeNoiseIntensity, float AdModeShadowIntensity, float AdModeGamma, float AdModeHalation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUISceneRendering_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLastTickGIActor_Internal(nint @this, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroUI3DState __GetUISceneRenderingState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroGlobalGIActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroGISystem_Internal(nint InWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __End3DUISceneRendering_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DoTransition_Internal(nint @this, FName CollectionName, int TransitionState, float TransitionTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyHDRMetaData_Internal(nint InWorld, float UINit, float GlobalNit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEyeProtectionTexture_Internal(nint InWorld, float TextureIntensityID, float EnvironmentID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEyeProtectionTemperature_Internal(nint InWorld, float Temperature, float EnvironmentID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEyeProtectionStrength_Internal(nint InWorld, float EyeProtectIntensity, float EnvironmentID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEyeProtectionEnvironment_Internal(nint InWorld, float EnvironmentID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyEyeProtectionBrightness_Internal(nint InWorld, float Brightness, float EnvironmentID);

	static UKuroGISystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroGISystem");
	}

	protected UKuroGISystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
