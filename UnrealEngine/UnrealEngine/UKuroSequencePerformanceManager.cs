using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSequencePerformanceManager")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroSequencePerformanceManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSequencePerformanceManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSequencePerformanceManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSequencePerformanceManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UpdateFrameExtractionRegions(UObject? WorldContextObject, bool bUseRegions, bool bRegion0Enabled, AActor? Region0Actor, FVector Region0Center, float Region0Radius, float Region0Feather, float Region0Strength, bool bRegion1Enabled, AActor? Region1Actor, FVector Region1Center, float Region1Radius, float Region1Feather, float Region1Strength)
	{
		__UpdateFrameExtractionRegions_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bUseRegions, bRegion0Enabled, Region0Actor?.NativePtr ?? IntPtr.Zero, Region0Center, Region0Radius, Region0Feather, Region0Strength, bRegion1Enabled, Region1Actor?.NativePtr ?? IntPtr.Zero, Region1Center, Region1Radius, Region1Feather, Region1Strength);
	}

	public static void UpdateCustomLightShaft(UObject? WorldContextObject, bool bUseActorPosition, AActor? OriginActor, FVector OriginPosition, float Range, float Softness, FLinearColor Color, float BackColorIntensity, float OcclusionDepthRange, FVector2D MaskUVTile, FVector2D MaskUVOffset, float MaskStrength, float DepthInfluence)
	{
		__UpdateCustomLightShaft_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bUseActorPosition, OriginActor?.NativePtr ?? IntPtr.Zero, OriginPosition, Range, Softness, Color, BackColorIntensity, OcclusionDepthRange, MaskUVTile, MaskUVOffset, MaskStrength, DepthInfluence);
	}

	public unsafe static void SimpleExecuteCommand(string Command)
	{
		FString Command2 = FString.AllocTemp(Command);
		__SimpleExecuteCommand_Internal(in Command2);
		FString.NativeDestruct(&Command2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPerformanceMode(EKuroPerformanceMode CurrentPerformanceMode);

	public static void OpenKuroPerformanceModeInPhotographModel(UKuroSequenceConsoleCommandDataAsset? PhotographModelDA)
	{
		__OpenKuroPerformanceModeInPhotographModel_Internal(PhotographModelDA?.NativePtr ?? IntPtr.Zero);
	}

	public void OpenKuroPerformanceModeInEditor()
	{
		__OpenKuroPerformanceModeInEditor_Internal(NativePtr);
	}

	public static void OpenKuroPerformanceMode(ULevelSequence? Sequence)
	{
		__OpenKuroPerformanceMode_Internal(Sequence?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLowMemoryDeviceInPerformance();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetTotalPhysicalMemoryInPerformance();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetShadowUpdateCVar();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern TEnumAsByte<EKuroPerformanceMode> GetPerformanceMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCurrentFrameTime();

	public unsafe static void ExecuteCommandInPerformance(string Command)
	{
		FString Command2 = FString.AllocTemp(Command);
		__ExecuteCommandInPerformance_Internal(in Command2);
		FString.NativeDestruct(&Command2);
	}

	public static void EditPerformanceConfiguration(TArray<string>? CmdArray)
	{
		__EditPerformanceConfiguration_Internal((CmdArray ?? new TArray<string>()).NativePtr);
	}

	public void CloseKuroPerformanceModeInEditor()
	{
		__CloseKuroPerformanceModeInEditor_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CloseKuroPerformanceMode();

	public static void ClearFrameExtractionRegions(UObject? WorldContextObject)
	{
		__ClearFrameExtractionRegions_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearCustomLightShaft(UObject? WorldContextObject)
	{
		__ClearCustomLightShaft_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AlwaysTriggered();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateFrameExtractionRegions_Internal(nint WorldContextObject, bool bUseRegions, bool bRegion0Enabled, nint Region0Actor, FVector Region0Center, float Region0Radius, float Region0Feather, float Region0Strength, bool bRegion1Enabled, nint Region1Actor, FVector Region1Center, float Region1Radius, float Region1Feather, float Region1Strength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCustomLightShaft_Internal(nint WorldContextObject, bool bUseActorPosition, nint OriginActor, FVector OriginPosition, float Range, float Softness, FLinearColor Color, float BackColorIntensity, float OcclusionDepthRange, FVector2D MaskUVTile, FVector2D MaskUVOffset, float MaskStrength, float DepthInfluence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimpleExecuteCommand_Internal(in FString Command);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenKuroPerformanceModeInPhotographModel_Internal(nint PhotographModelDA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenKuroPerformanceModeInEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenKuroPerformanceMode_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteCommandInPerformance_Internal(in FString Command);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditPerformanceConfiguration_Internal(nint CmdArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CloseKuroPerformanceModeInEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearFrameExtractionRegions_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCustomLightShaft_Internal(nint WorldContextObject);

	static UKuroSequencePerformanceManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSequencePerformanceManager");
	}

	protected UKuroSequencePerformanceManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
