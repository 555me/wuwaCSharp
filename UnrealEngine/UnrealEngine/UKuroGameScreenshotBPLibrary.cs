using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGameScreenshotBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SaveScreenshot_FunctionParams
	{
		[FieldOffset(0)]
		public FString FilePath;

		[FieldOffset(16)]
		public int Width;

		[FieldOffset(20)]
		public int Height;

		[FieldOffset(24)]
		public byte Colors;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SaveColorArrayToOpenHarmonyAlbum_FunctionParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte BitMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SaveColorArrayToIosAlbum_FunctionParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte Colors;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SaveColorArrayToAndroidAlbum_FunctionParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte BitMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __PrepareTakeScreenshot_FunctionParams
	{
		[FieldOffset(0)]
		public nint Outer;

		[FieldOffset(8)]
		public FString InFilename;

		[FieldOffset(24)]
		public FVector2D MinCaptureRegion;

		[FieldOffset(32)]
		public FVector2D MaxCaptureRegion;

		[FieldOffset(40)]
		public float ScreenshotResolutionX;

		[FieldOffset(44)]
		public float ScreenshotResolutionY;

		[FieldOffset(48)]
		public bool SaveFile;

		[FieldOffset(52)]
		public int ResolutionMultiplier;

		[FieldOffset(56)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPhotoLibraryAuthorized_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __ConvertColorsToBitmap_FunctionParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte Colors;

		[FieldOffset(24)]
		public byte BitMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CompressConvertColorsToBitmap_FunctionParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte Colors;

		[FieldOffset(24)]
		public byte BitMap;
	}

	public new const string __ObjectPath = "/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SaveScreenshot_NativeFunctionPtr;

	private static nint __SaveColorArrayToOpenHarmonyAlbum_NativeFunctionPtr;

	private static nint __SaveColorArrayToIosAlbum_NativeFunctionPtr;

	private static nint __SaveColorArrayToAndroidAlbum_NativeFunctionPtr;

	private static nint __PrepareTakeScreenshot_NativeFunctionPtr;

	private static nint __IsPhotoLibraryAuthorized_NativeFunctionPtr;

	private static nint __ConvertColorsToBitmap_NativeFunctionPtr;

	private static nint __CompressConvertColorsToBitmap_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SaveScreenshot(string FilePath, int Width, int Height, in TArray<FColor>? Colors)
	{
		__SaveScreenshot_FunctionParams* ptr = (__SaveScreenshot_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveScreenshot_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->FilePath, FilePath);
		ptr->Width = Width;
		ptr->Height = Height;
		TArray<FColor>? obj = Colors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Colors));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveScreenshot_NativeFunctionPtr, ptr);
		Colors?.MoveAssign((nint)(&ptr->Colors));
		UnrealReflectionUtils.DestroyStruct(__SaveScreenshot_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SaveColorArrayToOpenHarmonyAlbum(int Width, int Height, TArray<byte>? BitMap)
	{
		__SaveColorArrayToOpenHarmonyAlbum_FunctionParams* ptr = (__SaveColorArrayToOpenHarmonyAlbum_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveColorArrayToOpenHarmonyAlbum_NativeFunctionPtr, ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		BitMap?.CopyTo((nint)(&ptr->BitMap));
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveColorArrayToOpenHarmonyAlbum_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SaveColorArrayToOpenHarmonyAlbum_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SaveColorArrayToIosAlbum(int Width, int Height, TArray<FColor>? Colors)
	{
		__SaveColorArrayToIosAlbum_FunctionParams* ptr = (__SaveColorArrayToIosAlbum_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveColorArrayToIosAlbum_NativeFunctionPtr, ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		Colors?.CopyTo((nint)(&ptr->Colors));
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveColorArrayToIosAlbum_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SaveColorArrayToIosAlbum_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SaveColorArrayToAndroidAlbum(int Width, int Height, TArray<byte>? BitMap)
	{
		__SaveColorArrayToAndroidAlbum_FunctionParams* ptr = (__SaveColorArrayToAndroidAlbum_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveColorArrayToAndroidAlbum_NativeFunctionPtr, ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		BitMap?.CopyTo((nint)(&ptr->BitMap));
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveColorArrayToAndroidAlbum_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SaveColorArrayToAndroidAlbum_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static UGameScreenshotTask? PrepareTakeScreenshot(UObject? Outer, string InFilename, FVector2D MinCaptureRegion, FVector2D MaxCaptureRegion, float ScreenshotResolutionX, float ScreenshotResolutionY, bool SaveFile, int ResolutionMultiplier = 1)
	{
		__PrepareTakeScreenshot_FunctionParams* ptr = (__PrepareTakeScreenshot_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PrepareTakeScreenshot_NativeFunctionPtr, ptr);
		ptr->Outer = Outer?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->InFilename, InFilename);
		ptr->MinCaptureRegion = MinCaptureRegion;
		ptr->MaxCaptureRegion = MaxCaptureRegion;
		ptr->ScreenshotResolutionX = ScreenshotResolutionX;
		ptr->ScreenshotResolutionY = ScreenshotResolutionY;
		ptr->SaveFile = SaveFile;
		ptr->ResolutionMultiplier = ResolutionMultiplier;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PrepareTakeScreenshot_NativeFunctionPtr, ptr);
		UGameScreenshotTask? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameScreenshotTask>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__PrepareTakeScreenshot_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPhotoLibraryAuthorized()
	{
		__IsPhotoLibraryAuthorized_FunctionParams* ptr = (__IsPhotoLibraryAuthorized_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPhotoLibraryAuthorized_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPhotoLibraryAuthorized_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void ConvertColorsToBitmap(int Width, int Height, in TArray<FColor>? Colors, ref TArray<byte>? BitMap)
	{
		__ConvertColorsToBitmap_FunctionParams* ptr = (__ConvertColorsToBitmap_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ConvertColorsToBitmap_NativeFunctionPtr, ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		TArray<FColor>? obj = Colors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Colors));
		}
		TArray<byte>? obj2 = BitMap;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->BitMap));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ConvertColorsToBitmap_NativeFunctionPtr, ptr);
		Colors?.MoveAssign((nint)(&ptr->Colors));
		BitMap?.MoveAssign((nint)(&ptr->BitMap));
		UnrealReflectionUtils.DestroyStruct(__ConvertColorsToBitmap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void CompressConvertColorsToBitmap(int Width, int Height, in TArray<FColor>? Colors, ref TArray<byte>? BitMap)
	{
		__CompressConvertColorsToBitmap_FunctionParams* ptr = (__CompressConvertColorsToBitmap_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CompressConvertColorsToBitmap_NativeFunctionPtr, ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		TArray<FColor>? obj = Colors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Colors));
		}
		TArray<byte>? obj2 = BitMap;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->BitMap));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CompressConvertColorsToBitmap_NativeFunctionPtr, ptr);
		Colors?.MoveAssign((nint)(&ptr->Colors));
		BitMap?.MoveAssign((nint)(&ptr->BitMap));
		UnrealReflectionUtils.DestroyStruct(__CompressConvertColorsToBitmap_NativeFunctionPtr, ptr);
	}

	static UKuroGameScreenshotBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameScreenshot.KuroGameScreenshotBPLibrary");
	}

	protected UKuroGameScreenshotBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
