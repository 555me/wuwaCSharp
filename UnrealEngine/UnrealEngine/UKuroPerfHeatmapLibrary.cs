using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KuroPerfHeatmapLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerfHeatmapLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KuroPerfHeatmapLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPerfHeatmapLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerfHeatmapLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void WaitForRenderAssetsStreamingFinished();

	public static TArray<bool> TestCameraIntersectSceneComponent(UCameraComponent? Camera, in TArray<USceneComponent>? SceneComponents)
	{
		return new TArray<bool>(__TestCameraIntersectSceneComponent_Internal(Camera?.NativePtr ?? IntPtr.Zero, (SceneComponents ?? new TArray<USceneComponent>()).NativePtr), null);
	}

	public static TArray<bool> TestBoxIntersectSceneComponent(FBox Box, in TArray<USceneComponent>? SceneComponents)
	{
		return new TArray<bool>(__TestBoxIntersectSceneComponent_Internal(Box, (SceneComponents ?? new TArray<USceneComponent>()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPreviewES3();

	public unsafe static bool SaveFile(string Content, string Path)
	{
		FString Content2 = FString.AllocTemp(Content);
		FString Path2 = FString.AllocTemp(Path);
		bool result = __SaveFile_Internal(in Content2, in Path2);
		FString.NativeDestruct(&Content2);
		FString.NativeDestruct(&Path2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsShaderCompiling();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsCapturingFinished();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetStatIncMax(FName StatName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetStatIncAverage(FName StatName);

	public static TArray<FName> GetStatGroupNames(FName GroupName)
	{
		return new TArray<FName>(__GetStatGroupNames_Internal(GroupName), null);
	}

	public static int GetNumTrianglesOfStaticMesh(UStaticMesh? StaticMesh, int LOD)
	{
		return __GetNumTrianglesOfStaticMesh_Internal(StaticMesh?.NativePtr ?? IntPtr.Zero, LOD);
	}

	public unsafe static UClassStackOnlyPtr FindClassByName(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		nint num = __FindClassByName_Internal(in Name2);
		FString.NativeDestruct(&Name2);
		return num;
	}

	public static FKuroFrameStatsCaptureResult EndCaptureFrameStats()
	{
		return new FKuroFrameStatsCaptureResult(__EndCaptureFrameStats_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BeginCaptureFrameStatsMode(int NumFrames, int DelayFrames, EKuroFrameStatsCaptureMode Mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BeginCaptureFrameStats(int NumFrames, int DelayFrames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TestCameraIntersectSceneComponent_Internal(nint Camera, nint SceneComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TestBoxIntersectSceneComponent_Internal(FBox Box, nint SceneComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SaveFile_Internal(in FString Content, in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStatGroupNames_Internal(FName GroupName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumTrianglesOfStaticMesh_Internal(nint StaticMesh, int LOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindClassByName_Internal(in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __EndCaptureFrameStats_Internal();

	static UKuroPerfHeatmapLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KuroPerfHeatmapLibrary");
	}

	protected UKuroPerfHeatmapLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
