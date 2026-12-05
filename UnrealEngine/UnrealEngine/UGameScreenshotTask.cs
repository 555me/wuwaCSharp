#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameScreenshot.GameScreenshotTask")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class UGameScreenshotTask : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameScreenshot.GameScreenshotTask";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnTakeScreenshotCapturedDelegate;

	private FOnTakeScreenshotCaptured? _OnTakeScreenshotCapturedDelegate;

	internal static int __PropertyOffset_OnTakeScreenshotCompressedDelegate;

	private FOnTakeScreenshotCompressed? _OnTakeScreenshotCompressedDelegate;

	internal static int __PropertyOffset_OnIOSPhotoLibraryAuthorizationCompletedDelegate;

	private FOnIOSPhotoLibraryAuthorizationCompleted? _OnIOSPhotoLibraryAuthorizationCompletedDelegate;

	internal static int __PropertyOffset_OnHighResShotSavedDelegate;

	private FOnHighResShotSaved? _OnHighResShotSavedDelegate;

	public FOnTakeScreenshotCaptured OnTakeScreenshotCapturedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnTakeScreenshotCapturedDelegate ?? (_OnTakeScreenshotCapturedDelegate = new FOnTakeScreenshotCaptured(NativePtr + __PropertyOffset_OnTakeScreenshotCapturedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTakeScreenshotCapturedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnTakeScreenshotCompressed OnTakeScreenshotCompressedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnTakeScreenshotCompressedDelegate ?? (_OnTakeScreenshotCompressedDelegate = new FOnTakeScreenshotCompressed(NativePtr + __PropertyOffset_OnTakeScreenshotCompressedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTakeScreenshotCompressedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnIOSPhotoLibraryAuthorizationCompleted OnIOSPhotoLibraryAuthorizationCompletedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnIOSPhotoLibraryAuthorizationCompletedDelegate ?? (_OnIOSPhotoLibraryAuthorizationCompletedDelegate = new FOnIOSPhotoLibraryAuthorizationCompleted(NativePtr + __PropertyOffset_OnIOSPhotoLibraryAuthorizationCompletedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnIOSPhotoLibraryAuthorizationCompletedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnHighResShotSaved OnHighResShotSavedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnHighResShotSavedDelegate ?? (_OnHighResShotSavedDelegate = new FOnHighResShotSaved(NativePtr + __PropertyOffset_OnHighResShotSavedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHighResShotSavedDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameScreenshotTask()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameScreenshotTask(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool TakeScreenshotHighRes(int MultiplierScale)
	{
		return __TakeScreenshotHighRes_Internal(NativePtr, MultiplierScale);
	}

	public bool TakeScreenshot()
	{
		return __TakeScreenshot_Internal(NativePtr);
	}

	public void Reset()
	{
		__Reset_Internal(NativePtr);
	}

	public void RequestIOSPhotoLibraryAuthorization()
	{
		__RequestIOSPhotoLibraryAuthorization_Internal(NativePtr);
	}

	public void OnScreenshotCompressed(in TArray<byte>? CompressedBitMap)
	{
		__OnScreenshotCompressed_Internal(NativePtr, (CompressedBitMap ?? new TArray<byte>()).NativePtr);
	}

	public void OnScreenshotCaptured(int Width, int Height, in TArray<FColor>? Colors)
	{
		__OnScreenshotCaptured_Internal(NativePtr, Width, Height, (Colors ?? new TArray<FColor>()).NativePtr);
	}

	public void OnIOSPhotoLibraryAuthorizationCompleted(bool IsGranted)
	{
		__OnIOSPhotoLibraryAuthorizationCompleted_Internal(NativePtr, IsGranted);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TakeScreenshotHighRes_Internal(nint @this, int MultiplierScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TakeScreenshot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Reset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestIOSPhotoLibraryAuthorization_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnScreenshotCompressed_Internal(nint @this, nint CompressedBitMap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnScreenshotCaptured_Internal(nint @this, int Width, int Height, nint Colors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnIOSPhotoLibraryAuthorizationCompleted_Internal(nint @this, bool IsGranted);

	static UGameScreenshotTask()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameScreenshot.GameScreenshotTask");
	}

	protected UGameScreenshotTask(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
