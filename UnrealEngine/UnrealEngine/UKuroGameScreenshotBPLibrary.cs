using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGameScreenshotBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGameScreenshotBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGameScreenshotBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SaveScreenshot(string FilePath, int Width, int Height, in TArray<FColor>? Colors)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		__SaveScreenshot_Internal(in FilePath2, Width, Height, (Colors ?? new TArray<FColor>()).NativePtr);
		FString.NativeDestruct(&FilePath2);
	}

	public static void SaveColorArrayToOpenHarmonyAlbum(int Width, int Height, TArray<byte>? BitMap)
	{
		__SaveColorArrayToOpenHarmonyAlbum_Internal(Width, Height, (BitMap ?? new TArray<byte>()).NativePtr);
	}

	public static void SaveColorArrayToIosAlbum(int Width, int Height, TArray<FColor>? Colors)
	{
		__SaveColorArrayToIosAlbum_Internal(Width, Height, (Colors ?? new TArray<FColor>()).NativePtr);
	}

	public static void SaveColorArrayToAndroidAlbum(int Width, int Height, TArray<byte>? BitMap)
	{
		__SaveColorArrayToAndroidAlbum_Internal(Width, Height, (BitMap ?? new TArray<byte>()).NativePtr);
	}

	public unsafe static UGameScreenshotTask? PrepareTakeScreenshot(UObject? Outer, string InFilename, FVector2D MinCaptureRegion, FVector2D MaxCaptureRegion, float ScreenshotResolutionX, float ScreenshotResolutionY, bool SaveFile, int ResolutionMultiplier = 1)
	{
		FString InFilename2 = FString.AllocTemp(InFilename);
		UGameScreenshotTask? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameScreenshotTask>(__PrepareTakeScreenshot_Internal(Outer?.NativePtr ?? IntPtr.Zero, in InFilename2, MinCaptureRegion, MaxCaptureRegion, ScreenshotResolutionX, ScreenshotResolutionY, SaveFile, ResolutionMultiplier));
		FString.NativeDestruct(&InFilename2);
		return orCreateUObjectByNativePointer;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPhotoLibraryAuthorized();

	public static void ConvertColorsToBitmap(int Width, int Height, in TArray<FColor>? Colors, ref TArray<byte>? BitMap)
	{
		__ConvertColorsToBitmap_Internal(Width, Height, (Colors ?? new TArray<FColor>()).NativePtr, (BitMap ?? new TArray<byte>()).NativePtr);
	}

	public static void CompressConvertColorsToBitmap(int Width, int Height, in TArray<FColor>? Colors, ref TArray<byte>? BitMap)
	{
		__CompressConvertColorsToBitmap_Internal(Width, Height, (Colors ?? new TArray<FColor>()).NativePtr, (BitMap ?? new TArray<byte>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveScreenshot_Internal(in FString FilePath, int Width, int Height, nint Colors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveColorArrayToOpenHarmonyAlbum_Internal(int Width, int Height, nint BitMap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveColorArrayToIosAlbum_Internal(int Width, int Height, nint Colors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveColorArrayToAndroidAlbum_Internal(int Width, int Height, nint BitMap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PrepareTakeScreenshot_Internal(nint Outer, in FString InFilename, FVector2D MinCaptureRegion, FVector2D MaxCaptureRegion, float ScreenshotResolutionX, float ScreenshotResolutionY, bool SaveFile, int ResolutionMultiplier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConvertColorsToBitmap_Internal(int Width, int Height, nint Colors, nint BitMap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CompressConvertColorsToBitmap_Internal(int Width, int Height, nint Colors, nint BitMap);

	static UKuroGameScreenshotBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary");
	}

	protected UKuroGameScreenshotBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
