#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CineCameraComponent")]
[UnrealStructLayout(3664, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3664)]
public class UCineCameraComponent : UCameraComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CinematicCamera.CineCameraComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FilmbackSettings_DEPRECATED;

	private FCameraFilmbackSettings? _FilmbackSettings_DEPRECATED;

	internal static int __PropertyOffset_Filmback;

	private FCameraFilmbackSettings? _Filmback;

	internal static int __PropertyOffset_LensSettings;

	private FCameraLensSettings? _LensSettings;

	internal static int __PropertyOffset_FocusSettings;

	private FCameraFocusSettings? _FocusSettings;

	internal static int __PropertyOffset_CurrentFocalLength;

	internal static int __PropertyOffset_CurrentFocalLengthExtra;

	internal static int __PropertyOffset_CurrentAperture;

	internal static int __PropertyOffset_CurrentFocalRegion;

	internal static int __PropertyOffset_CurrentFocusDistance;

	internal static int __PropertyOffset_FilmbackPresets;

	private TArray<FNamedFilmbackPreset>? _FilmbackPresets;

	internal static int __PropertyOffset_LensPresets;

	private TArray<FNamedLensPreset>? _LensPresets;

	internal static int __PropertyOffset_DefaultFilmbackPresetName_DEPRECATED;

	internal static int __PropertyOffset_DefaultFilmbackPreset;

	internal static int __PropertyOffset_DefaultLensPresetName;

	internal static int __PropertyOffset_DefaultLensFocalLength;

	internal static int __PropertyOffset_DefaultLensFStop;

	public FCameraFilmbackSettings FilmbackSettings_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _FilmbackSettings_DEPRECATED ?? (_FilmbackSettings_DEPRECATED = new FCameraFilmbackSettings(NativePtr + __PropertyOffset_FilmbackSettings_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraFilmbackSettings.StaticStruct(), NativePtr + __PropertyOffset_FilmbackSettings_DEPRECATED, value.NativePtr);
		}
	}

	public FCameraFilmbackSettings Filmback
	{
		get
		{
			FastCheckIsValid();
			return _Filmback ?? (_Filmback = new FCameraFilmbackSettings(NativePtr + __PropertyOffset_Filmback, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraFilmbackSettings.StaticStruct(), NativePtr + __PropertyOffset_Filmback, value.NativePtr);
		}
	}

	public FCameraLensSettings LensSettings
	{
		get
		{
			FastCheckIsValid();
			return _LensSettings ?? (_LensSettings = new FCameraLensSettings(NativePtr + __PropertyOffset_LensSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraLensSettings.StaticStruct(), NativePtr + __PropertyOffset_LensSettings, value.NativePtr);
		}
	}

	public FCameraFocusSettings FocusSettings
	{
		get
		{
			FastCheckIsValid();
			return _FocusSettings ?? (_FocusSettings = new FCameraFocusSettings(NativePtr + __PropertyOffset_FocusSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraFocusSettings.StaticStruct(), NativePtr + __PropertyOffset_FocusSettings, value.NativePtr);
		}
	}

	public unsafe float CurrentFocalLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentFocalLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentFocalLength) = value;
		}
	}

	public unsafe float CurrentFocalLengthExtra
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentFocalLengthExtra);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentFocalLengthExtra) = value;
		}
	}

	public unsafe float CurrentAperture
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentAperture);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentAperture) = value;
		}
	}

	public unsafe float CurrentFocalRegion
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentFocalRegion);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentFocalRegion) = value;
		}
	}

	public unsafe float CurrentFocusDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentFocusDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentFocusDistance) = value;
		}
	}

	public TArray<FNamedFilmbackPreset> FilmbackPresets
	{
		get
		{
			FastCheckIsValid();
			return _FilmbackPresets ?? (_FilmbackPresets = new TArray<FNamedFilmbackPreset>(NativePtr + __PropertyOffset_FilmbackPresets, this));
		}
		set
		{
			FilmbackPresets.CopyAssign(value);
		}
	}

	public TArray<FNamedLensPreset> LensPresets
	{
		get
		{
			FastCheckIsValid();
			return _LensPresets ?? (_LensPresets = new TArray<FNamedLensPreset>(NativePtr + __PropertyOffset_LensPresets, this));
		}
		set
		{
			LensPresets.CopyAssign(value);
		}
	}

	public unsafe string DefaultFilmbackPresetName_DEPRECATED
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DefaultFilmbackPresetName_DEPRECATED));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DefaultFilmbackPresetName_DEPRECATED), value);
		}
	}

	public unsafe string DefaultFilmbackPreset
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DefaultFilmbackPreset));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DefaultFilmbackPreset), value);
		}
	}

	public unsafe string DefaultLensPresetName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DefaultLensPresetName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DefaultLensPresetName), value);
		}
	}

	public unsafe float DefaultLensFocalLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultLensFocalLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultLensFocalLength) = value;
		}
	}

	public unsafe float DefaultLensFStop
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultLensFStop);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultLensFStop) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCineCameraComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCineCameraComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetLensPresetByName(string InPresetName)
	{
		FString InPresetName2 = FString.AllocTemp(InPresetName);
		__SetLensPresetByName_Internal(NativePtr, in InPresetName2);
		FString.NativeDestruct(&InPresetName2);
	}

	public unsafe void SetFilmbackPresetByName(string InPresetName)
	{
		FString InPresetName2 = FString.AllocTemp(InPresetName);
		__SetFilmbackPresetByName_Internal(NativePtr, in InPresetName2);
		FString.NativeDestruct(&InPresetName2);
	}

	public void SetCurrentFocalLengthExtra(float InFocalLength)
	{
		__SetCurrentFocalLengthExtra_Internal(NativePtr, InFocalLength);
	}

	public void SetCurrentFocalLength(float InFocalLength)
	{
		__SetCurrentFocalLength_Internal(NativePtr, InFocalLength);
	}

	public float GetVerticalFieldOfView()
	{
		return __GetVerticalFieldOfView_Internal(NativePtr);
	}

	public static TArray<FNamedLensPreset> GetLensPresetsCopy()
	{
		return new TArray<FNamedLensPreset>(__GetLensPresetsCopy_Internal(), null);
	}

	public unsafe string GetLensPresetName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetLensPresetName_Internal(NativePtr));
	}

	public float GetHorizontalFieldOfView()
	{
		return __GetHorizontalFieldOfView_Internal(NativePtr);
	}

	public static TArray<FNamedFilmbackPreset> GetFilmbackPresetsCopy()
	{
		return new TArray<FNamedFilmbackPreset>(__GetFilmbackPresetsCopy_Internal(), null);
	}

	public unsafe string GetFilmbackPresetName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetFilmbackPresetName_Internal(NativePtr));
	}

	public unsafe string GetDefaultFilmbackPresetName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDefaultFilmbackPresetName_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLensPresetByName_Internal(nint @this, in FString InPresetName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFilmbackPresetByName_Internal(nint @this, in FString InPresetName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurrentFocalLengthExtra_Internal(nint @this, float InFocalLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurrentFocalLength_Internal(nint @this, float InFocalLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetVerticalFieldOfView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLensPresetsCopy_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetLensPresetName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHorizontalFieldOfView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFilmbackPresetsCopy_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFilmbackPresetName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDefaultFilmbackPresetName_Internal(nint @this);

	static UCineCameraComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CinematicCamera.CineCameraComponent");
	}

	protected UCineCameraComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
